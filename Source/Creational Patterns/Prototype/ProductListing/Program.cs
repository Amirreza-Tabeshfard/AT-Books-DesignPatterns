using ATBooks.DesignPatterns.Creational.Prototype.Models;

var original = new ProductListing
{
    Name = "Base Template",
    Tags = ["Item One", "Item Two"]
};

ProductListing copy = original.Clone();
copy.Tags.Add("Special offer");

Console.WriteLine($"Original: {original.Name} | {string.Join(", ", original.Tags)}");
Console.WriteLine($"Copy: {copy.Name} | {string.Join(", ", copy.Tags)}");