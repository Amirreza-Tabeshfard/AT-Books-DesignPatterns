namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;

public interface IUIFactory
{
    IButton CreateButton();
    ICheckbox CreateCheckbox();
}