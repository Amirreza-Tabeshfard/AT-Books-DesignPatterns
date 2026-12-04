namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;

public interface ITravelPackageFactory
{
    ITransport CreateTransport();
    IAccommodation CreateAccommodation();
}