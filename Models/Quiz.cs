using TmsCore.Interfaces;

namespace TmsCore.Models;

public class Quiz : IGradable
{
    public required string Title { get; init; }

    public required int CorrectAnswers { get; init; }

    public required int TotalQuestions { get; init; }

    public decimal CalculateGrade()
    {
        if (TotalQuestions == 0)
            return 0;

        return Math.Round(
            (decimal)CorrectAnswers / TotalQuestions * 100,
            2
        );
    }
}