using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Products;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

public sealed class GoogleHomeFactory : ISmartHomeFactory
{
    public ISmartLight CreateSmartLight() => new SmartLight("Google Home");
    public ISmartSpeaker CreateSmartSpeaker() => new SmartSpeaker("Google Home");
}