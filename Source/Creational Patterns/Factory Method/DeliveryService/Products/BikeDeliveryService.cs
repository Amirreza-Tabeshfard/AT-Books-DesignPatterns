using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Products;

public sealed class BikeDeliveryService : IDeliveryService
{
    public string Deliver(string orderNumber) => $"Order shipped by motorcycle courier: {orderNumber}";
}