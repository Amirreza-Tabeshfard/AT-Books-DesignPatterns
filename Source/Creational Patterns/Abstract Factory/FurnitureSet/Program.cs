using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

IFurnitureSetFactory[] factories =
[
    new ModernFurnitureFactory(),
    new ClassicFurnitureFactory()
];

foreach (IFurnitureSetFactory factory in factories)
{
    IChair firstProduct = factory.CreateChair();
    ISofa secondProduct = factory.CreateSofa();

    Console.WriteLine(secondProduct.DescribeWith(firstProduct));
}