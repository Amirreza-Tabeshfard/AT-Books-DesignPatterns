using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
using ATBooks.DesignPatterns.Creational.FactoryMethod.Products;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

public sealed class EspressoCreator : BeverageCreator
{
    protected override ICoffeeBeverage CreateProduct() => new EspressoBeverage();
}