using ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

FileStorageCreator[] creators =
[
    new LocalFileStorageCreator(),
    new CloudFileStorageCreator()
];

foreach (var creator in creators)
    Console.WriteLine(creator.Run("sample-file"));