using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

IChargingKitFactory[] factories =
[
    new USBCChargingFactory(),
    new LightningChargingFactory()
];

foreach (IChargingKitFactory factory in factories)
{
    ICharger firstProduct = factory.CreateCharger();
    ICable secondProduct = factory.CreateCable();

    Console.WriteLine(secondProduct.DescribeWith(firstProduct));
}