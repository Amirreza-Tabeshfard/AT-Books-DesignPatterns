using ATBooks.DesignPatterns.Creational.Prototype.Models;

var original = new CalendarEvent
{
    Name = "Base Template",
    Reminders = ["Item One", "Item Two"]
};

CalendarEvent copy = original.Clone();
copy.Reminders.Add("15-minute reminder");

Console.WriteLine($"Original: {original.Name} | {string.Join(", ", original.Reminders)}");
Console.WriteLine($"Copy: {copy.Name} | {string.Join(", ", copy.Reminders)}");