using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Products;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

public sealed class PCGearFactory : IGamingGearFactory
{
    public IController CreateController() => new Controller("PC");
    public IHeadset CreateHeadset() => new Headset("PC");
}