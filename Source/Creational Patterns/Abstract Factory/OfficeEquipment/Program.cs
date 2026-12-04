using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

IOfficeEquipmentFactory[] factories =
[
    new HomeOfficeFactory(),
    new EnterpriseOfficeFactory()
];

foreach (IOfficeEquipmentFactory factory in factories)
{
    IPrinter firstProduct = factory.CreatePrinter();
    IScanner secondProduct = factory.CreateScanner();

    Console.WriteLine(secondProduct.DescribeWith(firstProduct));
}