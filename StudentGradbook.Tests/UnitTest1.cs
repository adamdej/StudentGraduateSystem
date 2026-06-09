using Xunit;
using System.Collections.Generic;

public class StudentTests
{
    [Fact]
    public void Student_ShouldHaveCorrectFullName()
    {
        // Arrange
        Student student = new Student("ST001", "Sarah", "Ahmed", "CSD101");

        // Act
        string fullName = student.FullName;

        // Assert
        Assert.Equal("Sarah Ahmed", fullName);
    }

    [Fact]
    public void Student_ShouldStoreGradeCorrectly()
    {
        // Arrange
        Student student = new Student("ST001", "Sarah", "Ahmed", "CSD101");

        // Act
        student.Grades["Programming"] = new List<int> { 85, 90 };

        // Assert
        Assert.Equal(2, student.Grades["Programming"].Count);
        Assert.Contains(85, student.Grades["Programming"]);
    }

    [Fact]
    public void Student_GradesBetween0And100_ShouldBeValid()
    {
        // Arrange
        int grade = 85;

        // Act
        bool isValid = grade >= 0 && grade <= 100;

        // Assert
        Assert.True(isValid);
    }

    [Fact]
    public void Student_GradeAbove100_ShouldBeInvalid()
    {
        // Arrange
        int grade = 150;

        // Act
        bool isValid = grade >= 0 && grade <= 100;

        // Assert
        Assert.False(isValid);
    }

    [Fact]
    public void Student_ShouldStartWithNoGrades()
    {
        // Arrange + Act
        Student student = new Student("ST001", "Sarah", "Ahmed", "CSD101");

        // Assert
        Assert.Empty(student.Grades);
    }

    [Fact]
    public void Student_ShouldHaveCorrectCourseCode()
    {
        //Arrange
        Student student = new Student("ST001", "Sarah", "Ahmed", "CSD101");

        //Act
        string courseCode = student.CourseCode;

        //Assert
        Assert.Equal("CSD101", courseCode);
    }

        
}