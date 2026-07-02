using TmsCore.Interfaces;

namespace TmsCore.Models;

public class LabAssignment : IGradable
{
    public required string Title { get; init; }

    public required decimal Score { get; init; }

    public decimal CalculateGrade()
    {
        return Score;
    }
}