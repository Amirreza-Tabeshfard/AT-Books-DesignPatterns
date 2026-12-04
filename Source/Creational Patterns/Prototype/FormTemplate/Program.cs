using ATBooks.DesignPatterns.Creational.Prototype.Models;

var original = new FormTemplate
{
    Name = "Base Template",
    Questions = ["Item One", "Item Two"]
};

FormTemplate copy = original.Clone();
copy.Questions.Add("Emergency contact number");

Console.WriteLine($"Original: {original.Name} | {string.Join(", ", original.Questions)}");
Console.WriteLine($"Copy: {copy.Name} | {string.Join(", ", copy.Questions)}");