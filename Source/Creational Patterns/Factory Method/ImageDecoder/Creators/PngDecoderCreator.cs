using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
using ATBooks.DesignPatterns.Creational.FactoryMethod.Products;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

public sealed class PngDecoderCreator : ImageDecoderCreator
{
    protected override IImageDecoder CreateProduct() => new PngImageDecoder();
}