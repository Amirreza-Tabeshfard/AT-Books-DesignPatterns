using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Products;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

public sealed class EconomyCarPartsFactory : ICarPartsFactory
{
    public IEngine CreateEngine() => new Engine("Economy");
    public ITireSet CreateTireSet() => new TireSet("Economy");
}