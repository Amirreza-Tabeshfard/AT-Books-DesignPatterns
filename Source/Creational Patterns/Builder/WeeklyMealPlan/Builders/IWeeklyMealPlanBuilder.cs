using ATBooks.DesignPatterns.Creational.Builder.Models;
namespace ATBooks.DesignPatterns.Creational.Builder.Builders;

public interface IWeeklyMealPlanBuilder
{
    IWeeklyMealPlanBuilder ForWeek(string label);
    IWeeklyMealPlanBuilder WithDiet(string diet);
    IWeeklyMealPlanBuilder AddMeal(string meal);
    WeeklyMealPlan Build();
}