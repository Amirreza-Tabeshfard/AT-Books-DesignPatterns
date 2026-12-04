using ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

BeverageCreator[] creators =
[
    new EspressoCreator(),
    new TeaCreator()
];

foreach (var creator in creators)
    Console.WriteLine(creator.Run("Medium"));