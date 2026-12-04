using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Products;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

public sealed class ConsoleGearFactory : IGamingGearFactory
{
    public IController CreateController() => new Controller("Console");
    public IHeadset CreateHeadset() => new Headset("Console");
}