using ATBooks.DesignPatterns.Creational.Prototype.Abstractions;
namespace ATBooks.DesignPatterns.Creational.Prototype.Models;

public sealed class GameCharacter : IPrototype<GameCharacter>
{
    public string Name { get; set; } = "Original";
    public List<string> Abilities { get; set; } = new();

    public GameCharacter Clone() => new()
    {
        Name = Name + " - Copy",
        Abilities = new List<string>(Abilities)
    };
}