using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Products;

public sealed class Chair(string family) : IChair
{
    public string Describe() => $"{family} Chair";
}