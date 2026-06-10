# StudentGradbookSystem# Student Gradebook System

## Project Overview
A console-based Student Gradebook application built in C# (.NET 8). 
The app allows an instructor to manage students, assign grades, track 
course codes, manage an assessment waiting list, and log recent actions.

## Features
- Add new students with auto-generated student IDs and randomly assigned course codes
- View all students sorted alphabetically by last name
- Search for a student by ID (case insensitive)
- Remove a student by ID
- Add grades per subject with validation (0-100 only)
- Subject names are case insensitive to prevent duplicate subjects
- View grades and averages per subject for a student
- Calculate overall average grade for a student
- View all unique course codes
- Add students to an assessment waiting list (queue)
- Process the next student in the assessment queue
- View the full assessment waiting list
- Track recent actions log (stack)
- Display the top performing student based on overall average grade
- Display all students enrolled on a specific course code

## Collection Classes Used

| Collection | Type | Purpose |
|---|---|---|
| `List<Student>` | List | Stores all students |
| `Dictionary<string, List<int>>` | Dictionary | Stores grades by subject for each student |
| `HashSet<string>` | HashSet | Stores unique course codes, duplicates ignored automatically |
| `Queue<Student>` | Queue | Assessment waiting list, first in first out (FIFO) |
| `Stack<string>` | Stack | Recent actions log, last in first out (LIFO) |

## Testing
The project includes two test projects:

### xUnit Tests (UnitTest1.cs)
Basic unit tests written using xUnit covering:
- Student full name is correct
- Grades are stored correctly
- Grade validation between 0 and 100
- Student starts with no grades

### NUnit Tests (GradebookServiceTests.cs)
Comprehensive unit tests written using NUnit covering:
- Seeding initial data
- Adding and rejecting duplicate students
- Removing students
- Case insensitive student search
- Sorting students by last name
- Adding and validating grades
- Calculating subject and overall averages
- Managing course codes
- Assessment queue behaviour (FIFO)
- Recent actions stack behaviour (LIFO)
- Top performing student calculation
- Filtering students by course code

Both positive and negative tests are included to verify the system 
handles valid input correctly and rejects invalid input appropriately.

## How to Run

### Run the Gradebook App
```bash
cd StudentGradbookSystem
dotnet run
```

### Run the Tests
```bash
cd StudentGradbook.Tests
dotnet test
```

### Generate a Test Report
```bash
dotnet test --logger "html;logfilename=testresults.html"
```

## Technologies Used
- C# (.NET 8)
- NUnit 4.1.0
- xUnit
- NUnit3TestAdapter
- Microsoft.NET.Test.Sdk
- Git / GitHub for version control

## Project Structure
```
StudentGradebook/
├── StudentGradbookSystem/
│   ├── Program.cs            — console app and menu
│   ├── Student.cs            — student class with validation
│   ├── GradebookService.cs   — business logic and collection management
│   └── StudentGradbookSystem.csproj
└── StudentGradbook.Tests/
    ├── UnitTest1.cs          — xUnit tests
    ├── GradebookServiceTests.cs — NUnit tests
    └── StudentGradbook.Tests.csproj
```
