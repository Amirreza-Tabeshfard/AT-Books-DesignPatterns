using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Products;

public sealed class BusTicket : ITransportTicket
{
    public string CreateTicket(string passengerName) => $"Bus ticket issued for: {passengerName}";
}