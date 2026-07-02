using TmsCore.Models;
using TmsCore.Exceptions;

namespace TmsCore.Services;

public class EnrollmentService
{
    private readonly List<EnrollmentRecord> _enrollments = [];

    public async Task EnrollAsync(Student student, Course course)
    {
        // Simulate database delay
        await Task.Delay(1000);

        // Validation
        if (course.Capacity <= 0)
        {
            throw new CapacityReachedException(course.CourseCode);
        }

        // Create enrollment
        EnrollmentRecord enrollment = new(
            student.Id,
            course.CourseCode,
            DateTime.UtcNow
        );

        _enrollments.Add(enrollment);

        // Reduce capacity
        course.Capacity--;

        Console.WriteLine(
            $"{student.Name} enrolled in {course.Title}"
        );
    }

    public List<EnrollmentRecord> GetEnrollments()
    {
        return _enrollments;
    }
}