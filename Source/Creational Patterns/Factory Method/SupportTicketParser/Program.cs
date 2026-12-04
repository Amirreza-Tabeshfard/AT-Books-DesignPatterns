using ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

SupportTicketParserCreator[] creators =
[
    new EmailTicketParserCreator(),
    new WebFormTicketParserCreator()
];

foreach (var creator in creators)
    Console.WriteLine(creator.Run("sample-subject"));