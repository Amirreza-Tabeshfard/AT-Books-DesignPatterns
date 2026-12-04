using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Products;

public sealed class Charger(string family) : ICharger
{
    public string Describe() => $"{family} Charger";
}