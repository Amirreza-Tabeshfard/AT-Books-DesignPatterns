using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Products;

public sealed class PlainTextReceiptFormatter : IReceiptFormatter
{
    public string Format(string transaction) => $"Plain-text receipt: {transaction}";
}