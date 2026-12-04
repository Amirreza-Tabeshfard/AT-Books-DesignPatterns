using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

IPetCareKitFactory[] factories =
[
    new DogCareKitFactory(),
    new CatCareKitFactory()
];

foreach (IPetCareKitFactory factory in factories)
{
    IPetFood firstProduct = factory.CreatePetFood();
    IPetToy secondProduct = factory.CreatePetToy();

    Console.WriteLine(secondProduct.DescribeWith(firstProduct));
}