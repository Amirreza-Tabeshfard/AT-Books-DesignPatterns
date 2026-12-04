namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;

public interface IChargingKitFactory
{
    ICharger CreateCharger();
    ICable CreateCable();
}