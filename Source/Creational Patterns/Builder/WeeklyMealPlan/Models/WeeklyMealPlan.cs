namespace ATBooks.DesignPatterns.Creational.Builder.Models;

public sealed class WeeklyMealPlan
{
    public string WeekLabel { get; init; } = "Current week";
    public string Diet { get; init; } = "Balanced";
    public List<string> Meals { get; init; } = new();

    public override string ToString()
    {
        return $"Meal plan for {WeekLabel} ({Diet}): {string.Join(" | ", Meals)}";
    }
}