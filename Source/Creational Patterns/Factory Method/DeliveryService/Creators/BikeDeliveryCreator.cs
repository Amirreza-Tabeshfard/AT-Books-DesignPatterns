using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
using ATBooks.DesignPatterns.Creational.FactoryMethod.Products;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

public sealed class BikeDeliveryCreator : DeliveryCreator
{
    protected override IDeliveryService CreateProduct() => new BikeDeliveryService();
}