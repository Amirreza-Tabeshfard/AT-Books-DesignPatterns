namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;

public interface ICarPartsFactory
{
    IEngine CreateEngine();
    ITireSet CreateTireSet();
}