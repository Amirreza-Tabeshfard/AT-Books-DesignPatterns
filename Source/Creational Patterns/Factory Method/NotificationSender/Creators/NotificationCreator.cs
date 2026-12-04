using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

public abstract class NotificationCreator
{
    protected abstract INotificationSender CreateProduct();

    public string Run(string message)
    {
        INotificationSender product = CreateProduct();
        return product.Send(message);
    }
}