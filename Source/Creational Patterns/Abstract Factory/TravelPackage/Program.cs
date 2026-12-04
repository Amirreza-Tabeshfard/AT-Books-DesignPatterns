using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

ITravelPackageFactory[] factories =
[
    new BeachPackageFactory(),
    new CityPackageFactory()
];

foreach (ITravelPackageFactory factory in factories)
{
    ITransport firstProduct = factory.CreateTransport();
    IAccommodation secondProduct = factory.CreateAccommodation();

    Console.WriteLine(secondProduct.DescribeWith(firstProduct));
}