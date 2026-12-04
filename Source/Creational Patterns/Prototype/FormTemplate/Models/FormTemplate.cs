using ATBooks.DesignPatterns.Creational.Prototype.Abstractions;
namespace ATBooks.DesignPatterns.Creational.Prototype.Models;

public sealed class FormTemplate : IPrototype<FormTemplate>
{
    public string Name { get; set; } = "Original";
    public List<string> Questions { get; set; } = new();

    public FormTemplate Clone() => new()
    {
        Name = Name + " - Copy",
        Questions = new List<string>(Questions)
    };
}