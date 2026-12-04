using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
using ATBooks.DesignPatterns.Creational.FactoryMethod.Products;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

public sealed class CarDeliveryCreator : DeliveryCreator
{
    protected override IDeliveryService CreateProduct() => new CarDeliveryService();
}