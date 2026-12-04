namespace ATBooks.DesignPatterns.Creational.Builder.Models;

public sealed class TravelItinerary
{
    public string Destination { get; init; } = "Unknown";
    public int Days { get; init; } = 1;
    public string Hotel { get; init; } = "Not booked";
    public string Transport { get; init; } = "Personal vehicle";
    public List<string> Activities { get; init; } = new();

    public override string ToString()
    {
        return $"Trip to {Destination} for {Days} days; Stay: {Hotel}; Transport: {Transport}; Activities: {string.Join(", ", Activities)}";
    }
}