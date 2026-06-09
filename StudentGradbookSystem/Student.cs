namespace StudentGradebook;

public class Student
{
    public string StudentId { get; }
    public string FirstName { get; }
    public string LastName { get; }
    public string CourseCode { get; }
    public Dictionary<string, List<int>> Grades { get; } = new();

    public Student(string studentId, string firstName, string lastName, string courseCode)
    {
        if (string.IsNullOrWhiteSpace(studentId))
            throw new ArgumentException("Student ID is required.");
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name is required.");
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name is required.");
        if (string.IsNullOrWhiteSpace(courseCode))
            throw new ArgumentException("Course code is required.");

        StudentId = studentId;
        FirstName = firstName;
        LastName = lastName;
        CourseCode = courseCode;
    }

    public string FullName => $"{FirstName} {LastName}";

    public void AddGrade(string subject, int grade)
    {
        if (string.IsNullOrWhiteSpace(subject))
            throw new ArgumentException("Subject is required.");
        if (grade < 0 || grade > 100)
            throw new ArgumentException("Grade must be between 0 and 100.");

        if (!Grades.ContainsKey(subject))
        {
            Grades[subject] = new List<int>();
        }
        Grades[subject].Add(grade);
    }
}