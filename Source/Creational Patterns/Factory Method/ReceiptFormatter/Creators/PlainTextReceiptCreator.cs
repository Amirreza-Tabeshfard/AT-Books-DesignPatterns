using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
using ATBooks.DesignPatterns.Creational.FactoryMethod.Products;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

public sealed class PlainTextReceiptCreator : ReceiptCreator
{
    protected override IReceiptFormatter CreateProduct() => new PlainTextReceiptFormatter();
}