using ATBooks.DesignPatterns.Creational.Prototype.Abstractions;
namespace ATBooks.DesignPatterns.Creational.Prototype.Models;

public sealed class ResumeTemplate : IPrototype<ResumeTemplate>
{
    public string Name { get; set; } = "Original";
    public List<string> Sections { get; set; } = new();

    public ResumeTemplate Clone() => new()
    {
        Name = Name + " - Copy",
        Sections = new List<string>(Sections)
    };
}