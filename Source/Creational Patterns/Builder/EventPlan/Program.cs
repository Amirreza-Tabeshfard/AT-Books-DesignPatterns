using ATBooks.DesignPatterns.Creational.Builder.Builders;

EventPlanResult();

static void EventPlanResult()
{
    var result = new EventPlanBuilder().WithTitle("Birthday party").AtVenue("Garden venue").ForGuests(40).WithCatering("Dinner").AddSoundSystem().Build();
    Console.WriteLine(result);
}