using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
using ATBooks.DesignPatterns.Creational.FactoryMethod.Products;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

public sealed class BusTicketCreator : TicketCreator
{
    protected override ITransportTicket CreateProduct() => new BusTicket();
}