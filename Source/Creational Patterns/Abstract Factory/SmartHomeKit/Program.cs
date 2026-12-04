using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

ISmartHomeFactory[] factories =
[
    new HomeKitFactory(),
    new GoogleHomeFactory()
];

foreach (ISmartHomeFactory factory in factories)
{
    ISmartLight firstProduct = factory.CreateSmartLight();
    ISmartSpeaker secondProduct = factory.CreateSmartSpeaker();

    Console.WriteLine(secondProduct.DescribeWith(firstProduct));
}