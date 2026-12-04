using ATBooks.DesignPatterns.Creational.Prototype.Models;

var original = new TravelBooking
{
    Name = "Base Template",
    Passengers = ["Item One", "Item Two"]
};

TravelBooking copy = original.Clone();
copy.Passengers.Add("Mary");

Console.WriteLine($"Original: {original.Name} | {string.Join(", ", original.Passengers)}");
Console.WriteLine($"Copy: {copy.Name} | {string.Join(", ", copy.Passengers)}");