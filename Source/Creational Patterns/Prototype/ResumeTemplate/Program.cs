using ATBooks.DesignPatterns.Creational.Prototype.Models;

var original = new ResumeTemplate
{
    Name = "Base Template",
    Sections = ["Item One", "Item Two"]
};

ResumeTemplate copy = original.Clone();
copy.Sections.Add("Work experience");

Console.WriteLine($"Original: {original.Name} | {string.Join(", ", original.Sections)}");
Console.WriteLine($"Copy: {copy.Name} | {string.Join(", ", copy.Sections)}");