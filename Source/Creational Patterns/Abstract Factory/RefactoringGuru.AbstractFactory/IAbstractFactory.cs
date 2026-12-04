namespace ATBooks.DesignPatterns.Creational.AbstractFactory.RefactoringGuru;

public interface IAbstractFactory
{
    IAbstractProductA CreateProductA();

    IAbstractProductB CreateProductB();
}