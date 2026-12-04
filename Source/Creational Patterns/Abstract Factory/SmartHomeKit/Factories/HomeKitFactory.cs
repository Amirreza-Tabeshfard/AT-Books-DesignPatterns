using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Products;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

public sealed class HomeKitFactory : ISmartHomeFactory
{
    public ISmartLight CreateSmartLight() => new SmartLight("HomeKit");
    public ISmartSpeaker CreateSmartSpeaker() => new SmartSpeaker("HomeKit");
}