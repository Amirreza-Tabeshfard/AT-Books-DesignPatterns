using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

public abstract class BeverageCreator
{
    protected abstract ICoffeeBeverage CreateProduct();

    public string Run(string cupSize)
    {
        ICoffeeBeverage product = CreateProduct();
        return product.Prepare(cupSize);
    }
}