using TmsCore.Models;

namespace TmsCore.Helpers;

public static class ReportHelper
{
    public static void PrintStudents(List<Student> students)
    {
        Console.WriteLine("\n--- STUDENTS REPORT ---");

        foreach (var s in students)
        {
            Console.WriteLine(
                $"{s.Id} | {s.Name} | GPA: {s.GPA}"
            );
        }
    }

    public static void PrintHonors(List<Student> students)
    {
        Console.WriteLine("\n--- HONORS STUDENTS ---");

        var honors = students
            .Where(s => s.GPA >= 3.5m)
            .OrderByDescending(s => s.GPA);

        foreach (var s in honors)
        {
            Console.WriteLine(
                $"{s.Name} | GPA: {s.GPA}"
            );
        }
    }

    public static void PrintAverageGpa(List<Student> students)
    {
        decimal avg = students.Average(s => s.GPA);

        Console.WriteLine(
            $"\nAverage GPA: {avg}"
        );
    }
}