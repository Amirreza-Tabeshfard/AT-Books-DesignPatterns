using ATBooks.DesignPatterns.Creational.Builder.Builders;

TravelItineraryResult();

static void TravelItineraryResult()
{
    var result = new TravelItineraryBuilder().ToDestination("Shiraz").ForDays(3).StayAt("Traditional hotel").TravelBy("Train").AddActivity("Visit Hafez Tomb").AddActivity("Eram Garden").Build();
    Console.WriteLine(result);
}