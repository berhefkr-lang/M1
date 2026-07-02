namespace TmsCore.Models;

public class Student
{
    public required string Id { get; set; }

    public string Name
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name cannot be empty");

            field = value;
        }
    } = string.Empty;

    public int Age
    {
        get;
        set => field = value > 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value));
    }

    public decimal GPA
    {
        get;
        set => field = value >= 0 && value <= 4
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value));
    }
}