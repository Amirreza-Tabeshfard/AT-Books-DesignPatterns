using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Products;

public sealed class HtmlReceiptFormatter : IReceiptFormatter
{
    public string Format(string transaction) => $"HTML receipt: {transaction}";
}