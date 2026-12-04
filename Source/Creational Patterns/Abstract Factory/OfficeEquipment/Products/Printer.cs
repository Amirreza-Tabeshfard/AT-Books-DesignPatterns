using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Products;

public sealed class Printer(string family) : IPrinter
{
    public string Describe() => $"{family} Printer";
}