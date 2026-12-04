using ATBooks.DesignPatterns.Creational.Prototype.Abstractions;
namespace ATBooks.DesignPatterns.Creational.Prototype.Models;

public sealed class CalendarEvent : IPrototype<CalendarEvent>
{
    public string Name { get; set; } = "Original";
    public List<string> Reminders { get; set; } = new();

    public CalendarEvent Clone() => new()
    {
        Name = Name + " - Copy",
        Reminders = new List<string>(Reminders)
    };
}