using ATBooks.DesignPatterns.Creational.Builder.Models;
namespace ATBooks.DesignPatterns.Creational.Builder.Builders;

public sealed class TravelItineraryBuilder : ITravelItineraryBuilder
{
    private string _destination = "Unknown";
    private int _days = 1;
    private string _hotel = "Not booked";
    private string _transport = "Personal vehicle";
    private List<string> _activities = new();

    public ITravelItineraryBuilder ToDestination(string destination)
    {
        _destination = destination;
        return this;
    }

    public ITravelItineraryBuilder ForDays(int days)
    {
        _days = days;
        return this;
    }

    public ITravelItineraryBuilder StayAt(string hotel)
    {
        _hotel = hotel;
        return this;
    }

    public ITravelItineraryBuilder TravelBy(string transport)
    {
        _transport = transport;
        return this;
    }

    public ITravelItineraryBuilder AddActivity(string activity)
    {
        _activities.Add(activity);
        return this;
    }

    public TravelItinerary Build() => new()
    {
            Destination = _destination,
            Days = _days,
            Hotel = _hotel,
            Transport = _transport,
            Activities = new(_activities)
    };
}