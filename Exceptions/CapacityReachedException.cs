namespace TmsCore.Exceptions;

public class CapacityReachedException : Exception
{
    public string CourseCode { get; }

    public CapacityReachedException(string courseCode)
        : base($"Course {courseCode} has reached maximum capacity.")
    {
        CourseCode = courseCode;
    }
}