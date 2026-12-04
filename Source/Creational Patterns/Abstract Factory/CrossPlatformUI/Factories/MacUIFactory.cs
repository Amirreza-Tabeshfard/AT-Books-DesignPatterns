using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Products;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

public sealed class MacUIFactory : IUIFactory
{
    public IButton CreateButton() => new Button("macOS");
    public ICheckbox CreateCheckbox() => new Checkbox("macOS");
}