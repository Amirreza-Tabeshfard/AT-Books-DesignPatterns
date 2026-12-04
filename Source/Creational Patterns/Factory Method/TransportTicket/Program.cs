using ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

TicketCreator[] creators =
[
    new BusTicketCreator(),
    new TrainTicketCreator()
];

foreach (var creator in creators)
    Console.WriteLine(creator.Run("Alex Morgan"));