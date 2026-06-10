using NUnit.Framework;
using StudentGradebook;

namespace StudentGradebook.Tests;

[TestFixture]
public class GradebookServiceTests
{
    private GradebookService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _service = new GradebookService();
        _service.SeedData();
    }

    [Test]
    public void SeedData_ShouldCreateFiveStudents()
    {
        Assert.That(_service.GetAllStudents().Count, Is.EqualTo(5));
    }

    [Test]
    public void SeedData_ShouldCreateUniqueCourseCodes()
    {
        HashSet<string> courseCodes = _service.GetUniqueCourseCodes();
        Assert.That(courseCodes.Count, Is.EqualTo(4));
        Assert.That(courseCodes, Does.Contain("CSD101"));
        Assert.That(courseCodes, Does.Contain("JAV101"));
        Assert.That(courseCodes, Does.Contain("SDET202"));
        Assert.That(courseCodes, Does.Contain("DEVOPS301"));
    }

    [Test]
    public void AddStudent_ShouldAddStudentAndCourseCode()
    {
        Student student = new("ST006", "John", "Doe", "CYB101");
        bool added = _service.AddStudent(student);
        Assert.That(added, Is.True);
        Assert.That(_service.GetAllStudents().Count, Is.EqualTo(6));
        Assert.That(_service.CourseCodeExists("CYB101"), Is.True);
    }

    [Test]
    public void AddStudent_ShouldRejectDuplicateStudentId()
    {
        Student duplicate = new("ST001", "Sarah", "Ahmed", "CSD101");
        bool added = _service.AddStudent(duplicate);
        Assert.That(added, Is.False);
        Assert.That(_service.GetAllStudents().Count, Is.EqualTo(5));
    }


    [Test]
    public void RemoveStudentById_ShouldRemoveExistingStudent()
    {
        //Student? student = _service.FindStudentById("ST001");
        bool removed = _service.RemoveStudentById("ST001");
        Assert.That(removed, Is.True);
        Assert.That(_service.GetAllStudents().Count, Is.EqualTo(4));

    }

    [Test]
    public void RemoveStudentById_ShouldReturnFalseWhenStudentDoesNotExist()
    {
        //Student? student = _service.FindStudentById("ST999");
        bool removed = _service.RemoveStudentById("ST999");
        Assert.That(removed, Is.False);
        Assert.That(_service.GetAllStudents().Count, Is.EqualTo(5));
    }

    [Test]
    public void FindStudentById_ShouldBeCaseInsensitive()
    {
        Student? found = _service.FindStudentById("st001");
        Assert.That(found, Is.Not.Null);
    }

    [Test]
    public void GetStudentsSortedByLastName_ShouldReturnStudentsInLastNameOrder()
    {
        List<Student> sorted = _service.GetStudentsSortedByLastName();
        Assert.That(sorted[0].LastName, Is.EqualTo("Ahmed"));
    }

    [Test]
    public void AddGrade_ShouldAddGradeToSubject()
    {
        Student? student = _service.FindStudentById("ST001");
        _service.AddGrade("ST001", "Programming", 85);
        List<int> grades = student!.Grades["Programming"];
        Assert.That(grades, Does.Contain(85));
    }

    [Test]
    public void AddGrade_ShouldRejectInvalidLowGrade()
    {
        Action action = () => _service.AddGrade("ST001", "Programming", -1);
        Assert.Throws<ArgumentException>(action);
    }

    [Test]
    public void AddGrade_ShouldRejectInvalidHighGrade()
    {
        Action action = () => _service.AddGrade("ST001", "Programming", 101);
        Assert.Throws<ArgumentException>(action);
    }

    [Test]
    public void AddGrade_ShouldRejectUnknownStudent()
    {
        Action action = () => _service.AddGrade("ST999", "Programming", 85); // use action when testing for an exception, when testing for reulsts just call teh method directly
        Assert.Throws<ArgumentException>(action);
    }

    [Test]
    public void CalculateSubjectAverage_ShouldReturnCorrectAverage()
    {
        _service.AddGrade("ST001", "Programming", 80);
        _service.AddGrade("ST001", "Programming", 90);
        double average = _service.CalculateSubjectAverage("ST001", "Programming");
        Assert.That(average, Is.EqualTo(85));
    }
    

    [Test]
    public void CalculateOverallAverage_ShouldReturnCorrectAverage()
    {
        _service.AddGrade("ST001", "Programming", 80);
        _service.AddGrade("ST001", "Maths", 90);
        double average = _service.CalculateOverallAverage("ST001");
        Assert.That(average, Is.EqualTo(85));
    }

    [Test]
    public void AddCourseCode_ShouldReturnFalseForDuplicateCourseCode()
    {
        bool added = _service.AddCourseCode("CSD101");
        Assert.That(added, Is.False);
    }

    [Test]
    public void AddCourseCode_ShouldAddNewCourseCode()
    {
        bool added = _service.AddCourseCode("CYB101"); 
        Assert.That(added, Is.True);
        Assert.That(_service.CourseCodeExists("CYB101"), Is.True);
    }

    [Test]
    public void AddToAssessmentQueue_ShouldQueueStudent()
    {
        _service.AddToAssessmentQueue("ST001");
        Student? next = _service.PeekNextAssessmentStudent();
        Assert.That(next, Is.Not.Null);
        Assert.That(_service.GetAssessmentQueue().Count, Is.EqualTo(1));
    }

    [Test]
    public void PeekNextAssessmentStudent_ShouldReturnFirstStudentWithoutRemoving()
    {
        _service.AddToAssessmentQueue("ST001");
        _service.AddToAssessmentQueue("ST002");
        Student? next = _service.PeekNextAssessmentStudent();
        Assert.That(next!.StudentId, Is.EqualTo("ST001"));
        Assert.That(_service.GetAssessmentQueue().Count, Is.EqualTo(2));
    }

    [Test]
    public void ProcessNextAssessmentStudent_ShouldUseFifoOrder()
    {
        _service.AddToAssessmentQueue("ST001");
        _service.AddToAssessmentQueue("ST002");
        Student? next = _service.ProcessNextAssessmentStudent();
        Assert.That(next!.StudentId, Is.EqualTo("ST001"));
        Assert.That(_service.GetAssessmentQueue().Count, Is.EqualTo(1));
    }

    [Test]
    public void ProcessNextAssessmentStudent_ShouldReturnNullWhenQueueIsEmpty()
    {
        Student? next = _service.ProcessNextAssessmentStudent();
        Assert.That(next, Is.Null);
    }

    [Test]
    public void GetMostRecentAction_ShouldReturnLatestAction()
    {
        _service.AddToAssessmentQueue("ST001");
        string? check = _service.GetMostRecentAction();
        Assert.That(check, Is.EqualTo("Added ST001 to assessment queue"));
    }

    [Test]
    public void UndoMostRecentAction_ShouldRemoveLatestAction()
    {
        _service.AddToAssessmentQueue("ST001");
        string? undone = _service.UndoMostRecentAction();
        Assert.That(undone, Is.EqualTo("Added ST001 to assessment queue"));
        string? check = _service.GetMostRecentAction();
        Assert.That(check, Is.EqualTo("Seeded initial student data"));
    }

    [Test]
    public void GetTopPerformingStudent_ShouldReturnHighestAverageStudent()
    {
        _service.AddGrade("ST001", "Programming", 85);
        _service.AddGrade("ST002", "Programming", 90);
        Student? topstudent = _service.GetTopPerformingStudent();
        Assert.That(topstudent, Is.Not.Null);
        Assert.That(topstudent!.StudentId, Is.EqualTo("ST002"));

    }

    [Test]
    public void GetStudentsByCourseCode_ShouldReturnMatchingStudents()
    {
        List<Student> students = _service.GetStudentsByCourseCode("CSD101");
        Assert.That(students, Is.Not.Null);
        Assert.That(students.Count, Is.EqualTo(2));
        Assert.That(students[0].StudentId, Is.EqualTo("ST001"));
        Assert.That(students[1].StudentId, Is.EqualTo("ST005"));
    }
}