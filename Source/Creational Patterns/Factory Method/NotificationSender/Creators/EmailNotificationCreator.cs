using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
using ATBooks.DesignPatterns.Creational.FactoryMethod.Products;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

public sealed class EmailNotificationCreator : NotificationCreator
{
    protected override INotificationSender CreateProduct() => new EmailNotificationSender();
}