using ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

ImageDecoderCreator[] creators =
[
    new JpegDecoderCreator(),
    new PngDecoderCreator()
];

foreach (var creator in creators)
    Console.WriteLine(creator.Run("sample-file"));