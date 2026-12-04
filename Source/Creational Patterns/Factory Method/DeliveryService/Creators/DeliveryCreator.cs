using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

public abstract class DeliveryCreator
{
    protected abstract IDeliveryService CreateProduct();

    public string Run(string orderNumber)
    {
        IDeliveryService product = CreateProduct();
        return product.Deliver(orderNumber);
    }
}