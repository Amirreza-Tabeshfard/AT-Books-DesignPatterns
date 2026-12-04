using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

public abstract class SupportTicketParserCreator
{
    protected abstract ISupportTicketParser CreateProduct();

    public string Run(string subject)
    {
        ISupportTicketParser product = CreateProduct();
        return product.Parse(subject);
    }
}