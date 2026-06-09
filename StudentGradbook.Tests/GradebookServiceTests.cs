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
        // Complete this one yourself!
    }

    [Test]
    public void RemoveStudentById_ShouldRemoveExistingStudent()
    {
        // Complete this one yourself!
    }

    [Test]
    public void RemoveStudentById_ShouldReturnFalseWhenStudentDoesNotExist()
    {
        // Complete this one yourself!
    }

    [Test]
    public void FindStudentById_ShouldBeCaseInsensitive()
    {
        // Complete this one yourself!
    }

    [Test]
    public void GetStudentsSortedByLastName_ShouldReturnStudentsInLastNameOrder()
    {
        // Complete this one yourself!
    }

    [Test]
    public void AddGrade_ShouldAddGradeToSubject()
    {
        // Complete this one yourself!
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
        // Complete this one yourself!
    }

    [Test]
    public void AddGrade_ShouldRejectUnknownStudent()
    {
        // Complete this one yourself!
    }

    [Test]
    public void CalculateSubjectAverage_ShouldReturnCorrectAverage()
    {
        // Complete this one yourself!
    }

    [Test]
    public void CalculateOverallAverage_ShouldReturnCorrectAverage()
    {
        // Complete this one yourself!
    }

    [Test]
    public void AddCourseCode_ShouldReturnFalseForDuplicateCourseCode()
    {
        // Complete this one yourself!
    }

    [Test]
    public void AddCourseCode_ShouldAddNewCourseCode()
    {
        // Complete this one yourself!
    }

    [Test]
    public void AddToAssessmentQueue_ShouldQueueStudent()
    {
        // Complete this one yourself!
    }

    [Test]
    public void PeekNextAssessmentStudent_ShouldReturnFirstStudentWithoutRemoving()
    {
        // Complete this one yourself!
    }

    [Test]
    public void ProcessNextAssessmentStudent_ShouldUseFifoOrder()
    {
        // Complete this one yourself!
    }

    [Test]
    public void ProcessNextAssessmentStudent_ShouldReturnNullWhenQueueIsEmpty()
    {
        // Complete this one yourself!
    }

    [Test]
    public void GetMostRecentAction_ShouldReturnLatestAction()
    {
        // Complete this one yourself!
    }

    [Test]
    public void UndoMostRecentAction_ShouldRemoveLatestAction()
    {
        // Complete this one yourself!
    }

    [Test]
    public void GetTopPerformingStudent_ShouldReturnHighestAverageStudent()
    {
        // Complete this one yourself!
    }

    [Test]
    public void GetStudentsByCourseCode_ShouldReturnMatchingStudents()
    {
        // Complete this one yourself!
    }
}