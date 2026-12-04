using ATBooks.DesignPatterns.Creational.Prototype.Models;

var original = new PresentationSlide
{
    Name = "Base Template",
    Elements = ["Item One", "Item Two"]
};

PresentationSlide copy = original.Clone();
copy.Elements.Add("Sales chart");

Console.WriteLine($"Original: {original.Name} | {string.Join(", ", original.Elements)}");
Console.WriteLine($"Copy: {copy.Name} | {string.Join(", ", copy.Elements)}");