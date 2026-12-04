using ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

ReceiptCreator[] creators =
[
    new PlainTextReceiptCreator(),
    new HtmlReceiptCreator()
];

foreach (var creator in creators)
    Console.WriteLine(creator.Run("Payment of $49.99"));