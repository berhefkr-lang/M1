using TmsCore.Helpers;
using TmsCore.Models;
using TmsCore.Services;
using TmsCore.Exceptions;

Console.WriteLine("===== TMS CORE M1 =====");

// Students
List<Student> students =
[
    new Student { Id = "STU-001", Name = "Abeba", Age = 22, GPA = 3.8m },
    new Student { Id = "STU-002", Name = "Helen", Age = 24, GPA = 2.7m },
    new Student { Id = "STU-003", Name = "Sara", Age = 21, GPA = 3.9m }
];

// GPA STATUS
Console.WriteLine("\n--- GPA STATUS ---");

foreach (var s in students)
{
    string status = s.GPA switch
    {
        >= 3.5m => "Honors",
        >= 2.5m => "Good Standing",
        >= 2.0m => "Probation",
        _ => "Academic Warning"
    };

    Console.WriteLine($"{s.Name}: {status}");
}

// DICTIONARY
Console.WriteLine("\n--- DICTIONARY LOOKUP ---");

Dictionary<string, Student> registry = new()
{
    ["STU-001"] = students[0],
    ["STU-002"] = students[1],
    ["STU-003"] = students[2]
};

Student found = registry["STU-001"];

Console.WriteLine($"Found Student: {found.Name}");

// ADVANCED LINQ
Console.WriteLine("\n--- TOP GPA ---");

Student topStudent = students
    .OrderByDescending(s => s.GPA)
    .First();

Console.WriteLine($"Top Student: {topStudent.Name}");

Console.WriteLine("\n--- STUDENT COUNT ---");

Console.WriteLine($"Total Students: {students.Count}");

Console.WriteLine("\n--- ANY HONORS? ---");

bool hasHonors = students.Any(s => s.GPA >= 3.5m);

Console.WriteLine(hasHonors);

// COURSE
Course course = new()
{
    CourseCode = "CS101",
    Title = "C# Basics",
    Capacity = 2,
    Fee = 5000m
};

// REPORT HELPER
ReportHelper.PrintStudents(students);

ReportHelper.PrintHonors(students);

ReportHelper.PrintAverageGpa(students);

// PARALLEL ASYNC
Console.WriteLine("\n--- PARALLEL ASYNC ---");

Task task1 = Task.Delay(2000);
Task task2 = Task.Delay(2000);
Task task3 = Task.Delay(2000);

await Task.WhenAll(task1, task2, task3);

Console.WriteLine("All async tasks completed together");

// RECORD
var enrollment = new EnrollmentRecord(
    "STU-001",
    "CS101",
    DateTime.UtcNow
);

Console.WriteLine("\n--- ENROLLMENT RECORD ---");

Console.WriteLine(enrollment);

// QUIZ
Quiz quiz = new()
{
    Title = "C# Quiz",
    CorrectAnswers = 18,
    TotalQuestions = 20
};

Console.WriteLine($"\nQuiz Grade: {quiz.CalculateGrade()}%");

// ASYNC
Console.WriteLine("\n--- ASYNC ---");

await Task.Delay(1000);

Console.WriteLine("Async operation completed");

// ENROLLMENT SERVICE
Console.WriteLine("\n--- ENROLLMENT SERVICE ---");

EnrollmentService service = new();

try
{
    await service.EnrollAsync(students[0], course);

    await service.EnrollAsync(students[1], course);

    // Third should fail
    await service.EnrollAsync(students[2], course);
}
catch (CapacityReachedException ex)
{
    Console.WriteLine($"ERROR: {ex.Message}");
}

Console.WriteLine("\n--- FINAL ENROLLMENTS ---");

foreach (var e in service.GetEnrollments())
{
    Console.WriteLine(
        $"{e.StudentId} enrolled in {e.CourseCode}"
    );
}

// LAB ASSIGNMENT
Console.WriteLine("\n--- LAB ASSIGNMENT ---");

LabAssignment lab = new()
{
    Title = "EF Core Lab",
    Score = 95m
};

Console.WriteLine(
    $"Lab Grade: {lab.CalculateGrade()}%"
);
