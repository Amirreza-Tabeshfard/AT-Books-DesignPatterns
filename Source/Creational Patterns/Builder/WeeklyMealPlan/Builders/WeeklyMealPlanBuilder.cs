using ATBooks.DesignPatterns.Creational.Builder.Models;
namespace ATBooks.DesignPatterns.Creational.Builder.Builders;

public sealed class WeeklyMealPlanBuilder : IWeeklyMealPlanBuilder
{
    private string _weekLabel = "Current week";
    private string _diet = "Balanced";
    private List<string> _meals = new();

    public IWeeklyMealPlanBuilder ForWeek(string label)
    {
        _weekLabel = label;
        return this;
    }
    public IWeeklyMealPlanBuilder WithDiet(string diet)
    {
        _diet = diet;
        return this;
    }

    public IWeeklyMealPlanBuilder AddMeal(string meal)
    {
        _meals.Add(meal);
        return this;
    }

    public WeeklyMealPlan Build() => new()
    {
            WeekLabel = _weekLabel,
            Diet = _diet,
            Meals = new(_meals)
    };
}