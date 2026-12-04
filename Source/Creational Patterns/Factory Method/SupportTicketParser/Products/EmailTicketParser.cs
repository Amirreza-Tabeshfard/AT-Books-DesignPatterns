using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Products;

public sealed class EmailTicketParser : ISupportTicketParser
{
    public string Parse(string subject) => $"Support ticket created from email: {subject}";
}