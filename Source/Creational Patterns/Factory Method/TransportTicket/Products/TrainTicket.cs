using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Products;

public sealed class TrainTicket : ITransportTicket
{
    public string CreateTicket(string passengerName) => $"Train ticket issued for: {passengerName}";
}