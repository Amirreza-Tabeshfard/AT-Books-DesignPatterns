using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Products;

public sealed class EmailNotificationSender : INotificationSender
{
    public string Send(string message) => $"Email sent: {message}";
}