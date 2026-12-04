using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

public abstract class TicketCreator
{
    protected abstract ITransportTicket CreateProduct();

    public string Run(string passengerName)
    {
        ITransportTicket product = CreateProduct();
        return product.CreateTicket(passengerName);
    }
}