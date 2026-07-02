namespace TmsCore.Models;

public class Course
{
    public required string CourseCode { get; set; }

    public string Title
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Title is required");

            field = value;
        }
    } = string.Empty;

    public int Capacity
    {
        get;
        set => field = value > 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value));
    }

    public decimal Fee
    {
        get;
        set => field = value >= 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value));
    }
}