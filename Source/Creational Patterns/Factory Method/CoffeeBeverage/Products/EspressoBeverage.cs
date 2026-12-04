using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Products;

public sealed class EspressoBeverage : ICoffeeBeverage
{
    public string Prepare(string cupSize) => $"Espresso is ready: {cupSize}";
}