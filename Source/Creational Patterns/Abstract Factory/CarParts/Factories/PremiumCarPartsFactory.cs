using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Products;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

public sealed class PremiumCarPartsFactory : ICarPartsFactory
{
    public IEngine CreateEngine() => new Engine("Premium");
    public ITireSet CreateTireSet() => new TireSet("Premium");
}