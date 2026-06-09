namespace StudentGradebook;

public class GradebookService
{
    private readonly List<Student> _students = new();
    private readonly HashSet<string> _courseCodes = new();
    private readonly Queue<Student> _assessmentQueue = new();
    private readonly Stack<string> _recentActions = new();

    public void SeedData()
    {
        _students.Clear();
        _courseCodes.Clear();
        _assessmentQueue.Clear();
        _recentActions.Clear();

        AddStudent(new Student("ST001", "Sarah", "Ahmed", "CSD101"));
        AddStudent(new Student("ST002", "James", "Brown", "JAV101"));
        AddStudent(new Student("ST003", "Priya", "Patel", "SDET202"));
        AddStudent(new Student("ST004", "Michael", "Smith", "DEVOPS301"));
        AddStudent(new Student("ST005", "Aisha", "Khan", "CSD101"));

        _recentActions.Clear();
        _recentActions.Push("Seeded initial student data");
    }

    public bool AddStudent(Student student)
    {
        ArgumentNullException.ThrowIfNull(student);
        if (FindStudentById(student.StudentId) != null)
            return false;

        _students.Add(student);
        _courseCodes.Add(student.CourseCode);
        _recentActions.Push($"Added student {student.StudentId}");
        return true;
    }

    public bool RemoveStudentById(string studentId)
    {
        Student? student = FindStudentById(studentId);
        if (student == null)
            return false;

        _students.Remove(student);
        RemoveStudentFromAssessmentQueue(student.StudentId);
        RebuildCourseCodes();
        _recentActions.Push($"Removed student {studentId}");
        return true;
    }

    public Student? FindStudentById(string studentId)
    {
        return _students.FirstOrDefault(
            s => s.StudentId.Equals(studentId, StringComparison.OrdinalIgnoreCase)
        );
    }

    public List<Student> GetAllStudents()
    {
        return _students.ToList();
    }

    public List<Student> GetStudentsSortedByLastName()
    {
        return _students.OrderBy(s => s.LastName).ToList();
    }

    public void AddGrade(string studentId, string subject, int grade)
    {
        Student student = FindStudentById(studentId)
            ?? throw new ArgumentException("Student not found.");
        student.AddGrade(subject, grade);
        _recentActions.Push($"Added grade {grade} for {student.StudentId} in {subject}");
    }

    public Dictionary<string, List<int>> GetGradesForStudent(string studentId)
    {
        Student student = FindStudentById(studentId)
            ?? throw new ArgumentException("Student not found.");
        return student.Grades;
    }

    public double CalculateSubjectAverage(string studentId, string subject)
    {
        Student student = FindStudentById(studentId)
            ?? throw new ArgumentException("Student not found.");
        if (!student.Grades.ContainsKey(subject) || student.Grades[subject].Count == 0)
            throw new ArgumentException("No grades found for subject.");
        return student.Grades[subject].Average();
    }

    public double CalculateOverallAverage(string studentId)
    {
        Student student = FindStudentById(studentId)
            ?? throw new ArgumentException("Student not found.");
        List<int> allGrades = student.Grades.Values.SelectMany(g => g).ToList();
        return allGrades.Count == 0 ? 0 : allGrades.Average();
    }

    public HashSet<string> GetUniqueCourseCodes()
    {
        return _courseCodes.ToHashSet();
    }

    public bool CourseCodeExists(string courseCode)
    {
        return _courseCodes.Contains(courseCode);
    }

    public bool AddCourseCode(string courseCode)
    {
        if (string.IsNullOrWhiteSpace(courseCode))
            throw new ArgumentException("Course code is required.");
        bool added = _courseCodes.Add(courseCode);
        if (added)
            _recentActions.Push($"Added course code {courseCode}");
        return added;
    }

    public void AddToAssessmentQueue(string studentId)
    {
        Student student = FindStudentById(studentId)
            ?? throw new ArgumentException("Student not found.");
        _assessmentQueue.Enqueue(student);
        _recentActions.Push($"Added {student.StudentId} to assessment queue");
    }

    public Student? PeekNextAssessmentStudent()
    {
        return _assessmentQueue.Count == 0 ? null : _assessmentQueue.Peek();
    }

    public Student? ProcessNextAssessmentStudent()
    {
        if (_assessmentQueue.Count == 0)
            return null;
        Student student = _assessmentQueue.Dequeue();
        _recentActions.Push($"Processed assessment for {student.StudentId}");
        return student;
    }

    public List<Student> GetAssessmentQueue()
    {
        return _assessmentQueue.ToList();
    }

    public List<string> GetRecentActions()
    {
        return _recentActions.ToList();
    }

    public string? GetMostRecentAction()
    {
        return _recentActions.Count == 0 ? null : _recentActions.Peek();
    }

    public string? UndoMostRecentAction()
    {
        return _recentActions.Count == 0 ? null : _recentActions.Pop();
    }

    public Student? GetTopPerformingStudent()
    {
        return _students
            .Where(s => s.Grades.Any())
            .OrderByDescending(s => CalculateOverallAverage(s.StudentId))
            .FirstOrDefault();
    }

    public List<Student> GetStudentsByCourseCode(string courseCode)
    {
        return _students
            .Where(s => s.CourseCode.Equals(courseCode, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    private void RebuildCourseCodes()
    {
        _courseCodes.Clear();
        foreach (Student student in _students)
            _courseCodes.Add(student.CourseCode);
    }

    private void RemoveStudentFromAssessmentQueue(string studentId)
    {
        List<Student> remaining = _assessmentQueue
            .Where(s => !s.StudentId.Equals(studentId, StringComparison.OrdinalIgnoreCase))
            .ToList();
        _assessmentQueue.Clear();
        foreach (Student student in remaining)
            _assessmentQueue.Enqueue(student);
    }
}