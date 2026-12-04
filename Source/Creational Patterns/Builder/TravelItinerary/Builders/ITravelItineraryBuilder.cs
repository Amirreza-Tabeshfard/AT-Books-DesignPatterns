using ATBooks.DesignPatterns.Creational.Builder.Models;
namespace ATBooks.DesignPatterns.Creational.Builder.Builders;

public interface ITravelItineraryBuilder
{
    ITravelItineraryBuilder ToDestination(string destination);
    ITravelItineraryBuilder ForDays(int days);
    ITravelItineraryBuilder StayAt(string hotel);
    ITravelItineraryBuilder TravelBy(string transport);
    ITravelItineraryBuilder AddActivity(string activity);
    TravelItinerary Build();
}