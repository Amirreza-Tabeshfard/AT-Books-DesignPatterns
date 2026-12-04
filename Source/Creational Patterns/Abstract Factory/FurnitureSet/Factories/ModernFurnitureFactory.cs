using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Products;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

public sealed class ModernFurnitureFactory : IFurnitureSetFactory
{
    public IChair CreateChair() => new Chair("Modern");
    public ISofa CreateSofa() => new Sofa("Modern");
}