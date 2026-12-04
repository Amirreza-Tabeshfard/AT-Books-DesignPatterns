using ATBooks.DesignPatterns.Creational.Prototype.Abstractions;
namespace ATBooks.DesignPatterns.Creational.Prototype.Models;

public sealed class PresentationSlide : IPrototype<PresentationSlide>
{
    public string Name { get; set; } = "Original";
    public List<string> Elements { get; set; } = new();

    public PresentationSlide Clone() => new()
    {
        Name = Name + " - Copy",
        Elements = new List<string>(Elements)
    };
}