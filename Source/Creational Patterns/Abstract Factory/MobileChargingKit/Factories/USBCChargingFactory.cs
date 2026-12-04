using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Products;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

public sealed class USBCChargingFactory : IChargingKitFactory
{
    public ICharger CreateCharger() => new Charger("USB-C");
    public ICable CreateCable() => new Cable("USB-C");
}