using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Products;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

public sealed class LightningChargingFactory : IChargingKitFactory
{
    public ICharger CreateCharger() => new Charger("Lightning");
    public ICable CreateCable() => new Cable("Lightning");
}