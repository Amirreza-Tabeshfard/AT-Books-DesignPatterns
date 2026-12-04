namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;

public interface ISmartHomeFactory
{
    ISmartLight CreateSmartLight();
    ISmartSpeaker CreateSmartSpeaker();
}