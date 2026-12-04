using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Products;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

public sealed class CityPackageFactory : ITravelPackageFactory
{
    public ITransport CreateTransport() => new Transport("City");
    public IAccommodation CreateAccommodation() => new Accommodation("City");
}