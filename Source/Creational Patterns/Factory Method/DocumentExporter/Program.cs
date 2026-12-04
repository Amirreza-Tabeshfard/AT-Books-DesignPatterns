using ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

DocumentExporterCreator[] creators =
[
    new PdfExporterCreator(),
    new CsvExporterCreator()
];

foreach (var creator in creators)
    Console.WriteLine(creator.Run("sample-document"));