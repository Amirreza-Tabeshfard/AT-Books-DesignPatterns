using ATBooks.DesignPatterns.Creational.Builder.Builders;

WeeklyMealPlanResult();

static void WeeklyMealPlanResult()
{
    var result = new WeeklyMealPlanBuilder().ForWeek("Week 1").WithDiet("Low-sodium").AddMeal("Saturday: Lentil soup").AddMeal("Sunday: Chicken and rice").AddMeal("Monday: Soup").Build();
    Console.WriteLine(result);
}