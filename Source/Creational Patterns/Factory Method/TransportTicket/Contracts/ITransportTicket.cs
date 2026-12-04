namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;

public interface ITransportTicket
{
    string CreateTicket(string passengerName);
}