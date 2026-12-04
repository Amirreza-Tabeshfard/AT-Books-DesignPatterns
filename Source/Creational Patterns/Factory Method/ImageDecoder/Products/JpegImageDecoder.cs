using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Products;

public sealed class JpegImageDecoder : IImageDecoder
{
    public string Decode(string fileName) => $"JPEG image decoded: {fileName}";
}