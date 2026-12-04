namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;

public interface IFurnitureSetFactory
{
    IChair CreateChair();
    ISofa CreateSofa();
}