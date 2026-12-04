using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Products;

public sealed class WebFormTicketParser : ISupportTicketParser
{
    public string Parse(string subject) => $"Support ticket created from web form: {subject}";
}