using ATBooks.DesignPatterns.Creational.Prototype.Abstractions;
namespace ATBooks.DesignPatterns.Creational.Prototype.Models;

public sealed class InvoiceTemplate : IPrototype<InvoiceTemplate>
{
    public string Name { get; set; } = "Original";
    public List<string> LineDescriptions { get; set; } = new();

    public InvoiceTemplate Clone() => new()
    {
        Name = Name + " - Copy",
        LineDescriptions = new List<string>(LineDescriptions)
    };
}