using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

ICarPartsFactory[] factories =
[
    new EconomyCarPartsFactory(),
    new PremiumCarPartsFactory()
];

foreach (ICarPartsFactory factory in factories)
{
    IEngine firstProduct = factory.CreateEngine();
    ITireSet secondProduct = factory.CreateTireSet();

    Console.WriteLine(secondProduct.DescribeWith(firstProduct));
}