using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

IGamingGearFactory[] factories =
[
    new ConsoleGearFactory(),
    new PCGearFactory()
];

foreach (IGamingGearFactory factory in factories)
{
    IController firstProduct = factory.CreateController();
    IHeadset secondProduct = factory.CreateHeadset();

    Console.WriteLine(secondProduct.DescribeWith(firstProduct));
}