using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Products;

public sealed class PngImageDecoder : IImageDecoder
{
    public string Decode(string fileName) => $"PNG image decoded: {fileName}";
}