using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

public abstract class ReceiptCreator
{
    protected abstract IReceiptFormatter CreateProduct();

    public string Run(string transaction)
    {
        IReceiptFormatter product = CreateProduct();
        return product.Format(transaction);
    }
}