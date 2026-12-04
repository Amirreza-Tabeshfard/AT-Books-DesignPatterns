using ATBooks.DesignPatterns.Creational.Prototype.Abstractions;
namespace ATBooks.DesignPatterns.Creational.Prototype.Models;

public sealed class TravelBooking : IPrototype<TravelBooking>
{
    public string Name { get; set; } = "Original";
    public List<string> Passengers { get; set; } = new();

    public TravelBooking Clone() => new()
    {
        Name = Name + " - Copy",
        Passengers = new List<string>(Passengers)
    };
}