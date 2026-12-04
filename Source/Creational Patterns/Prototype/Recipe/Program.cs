using ATBooks.DesignPatterns.Creational.Prototype.Models;

var original = new Recipe
{
    Name = "Base Template",
    Ingredients = ["Item One", "Item Two"]
};

Recipe copy = original.Clone();
copy.Ingredients.Add("Saffron");

Console.WriteLine($"Original: {original.Name} | {string.Join(", ", original.Ingredients)}");
Console.WriteLine($"Copy: {copy.Name} | {string.Join(", ", copy.Ingredients)}");