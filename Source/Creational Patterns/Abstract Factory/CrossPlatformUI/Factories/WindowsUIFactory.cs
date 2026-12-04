using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Products;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

public sealed class WindowsUIFactory : IUIFactory
{
    public IButton CreateButton() => new Button("Windows");
    public ICheckbox CreateCheckbox() => new Checkbox("Windows");
}