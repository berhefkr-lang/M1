namespace TmsCore.Interfaces;

public interface IGradable
{
    string Title { get; }
    decimal CalculateGrade();
}