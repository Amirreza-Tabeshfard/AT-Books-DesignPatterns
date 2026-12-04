using ATBooks.DesignPatterns.Creational.Prototype.Models;

var original = new InvoiceTemplate
{
    Name = "Base Template",
    LineDescriptions = ["Item One", "Item Two"]
};

InvoiceTemplate copy = original.Clone();
copy.LineDescriptions.Add("Shipping fee");

Console.WriteLine($"Original: {original.Name} | {string.Join(", ", original.LineDescriptions)}");
Console.WriteLine($"Copy: {copy.Name} | {string.Join(", ", copy.LineDescriptions)}");