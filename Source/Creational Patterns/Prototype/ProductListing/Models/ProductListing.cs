using ATBooks.DesignPatterns.Creational.Prototype.Abstractions;
namespace ATBooks.DesignPatterns.Creational.Prototype.Models;

public sealed class ProductListing : IPrototype<ProductListing>
{
    public string Name { get; set; } = "Original";
    public List<string> Tags { get; set; } = new();

    public ProductListing Clone() => new()
    {
        Name = Name + " - Copy",
        Tags = new List<string>(Tags)
    };
}