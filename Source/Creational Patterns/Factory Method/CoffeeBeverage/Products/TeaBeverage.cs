using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Products;

public sealed class TeaBeverage : ICoffeeBeverage
{
    public string Prepare(string cupSize) => $"Tea is ready: {cupSize}";
}