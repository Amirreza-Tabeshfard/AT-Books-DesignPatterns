namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;

public interface IGamingGearFactory
{
    IController CreateController();
    IHeadset CreateHeadset();
}