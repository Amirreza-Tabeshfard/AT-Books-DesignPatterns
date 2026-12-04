using ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

ReportCreator[] creators =
[
    new SalesReportCreator(),
    new InventoryReportCreator()
];

foreach (var creator in creators)
    Console.WriteLine(creator.Run("Current month"));