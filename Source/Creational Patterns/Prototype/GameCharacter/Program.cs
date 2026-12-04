using ATBooks.DesignPatterns.Creational.Prototype.Models;

var original = new GameCharacter
{
    Name = "Base Template",
    Abilities = ["Item One", "Item Two"]
};

GameCharacter copy = original.Clone();
copy.Abilities.Add("Double jump");

Console.WriteLine($"Original: {original.Name} | {string.Join(", ", original.Abilities)}");
Console.WriteLine($"Copy: {copy.Name} | {string.Join(", ", copy.Abilities)}");