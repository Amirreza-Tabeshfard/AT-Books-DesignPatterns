using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
using ATBooks.DesignPatterns.Creational.FactoryMethod.Products;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

public sealed class TeaCreator : BeverageCreator
{
    protected override ICoffeeBeverage CreateProduct() => new TeaBeverage();
}