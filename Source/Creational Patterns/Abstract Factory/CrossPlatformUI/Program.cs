using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

IUIFactory[] factories =
[
    new WindowsUIFactory(),
    new MacUIFactory()
];

foreach (IUIFactory factory in factories)
{
    IButton firstProduct = factory.CreateButton();
    ICheckbox secondProduct = factory.CreateCheckbox();

    Console.WriteLine(secondProduct.DescribeWith(firstProduct));
}