using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Products;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

public sealed class ClassicFurnitureFactory : IFurnitureSetFactory
{
    public IChair CreateChair() => new Chair("Classic");
    public ISofa CreateSofa() => new Sofa("Classic");
}