using ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

DeliveryCreator[] creators =
[
    new BikeDeliveryCreator(),
    new CarDeliveryCreator()
];

foreach (var creator in creators)
    Console.WriteLine(creator.Run("ORD-1001"));