using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Products;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

public sealed class BeachPackageFactory : ITravelPackageFactory
{
    public ITransport CreateTransport() => new Transport("Beach");
    public IAccommodation CreateAccommodation() => new Accommodation("Beach");
}