using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
using ATBooks.DesignPatterns.Creational.FactoryMethod.Products;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

public sealed class EmailTicketParserCreator : SupportTicketParserCreator
{
    protected override ISupportTicketParser CreateProduct() => new EmailTicketParser();
}