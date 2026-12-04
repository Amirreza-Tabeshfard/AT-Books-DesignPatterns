using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Products;

public sealed class SmsNotificationSender : INotificationSender
{
    public string Send(string message) => $"SMS sent: {message}";
}