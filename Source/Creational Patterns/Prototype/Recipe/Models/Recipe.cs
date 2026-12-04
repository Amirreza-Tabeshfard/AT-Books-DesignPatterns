using ATBooks.DesignPatterns.Creational.Prototype.Abstractions;
namespace ATBooks.DesignPatterns.Creational.Prototype.Models;

public sealed class Recipe : IPrototype<Recipe>
{
    public string Name { get; set; } = "Original";
    public List<string> Ingredients { get; set; } = new();

    public Recipe Clone() => new()
    {
        Name = Name + " - Copy",
        Ingredients = new List<string>(Ingredients)
    };
}