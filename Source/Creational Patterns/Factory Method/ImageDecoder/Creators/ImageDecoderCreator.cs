using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

public abstract class ImageDecoderCreator
{
    protected abstract IImageDecoder CreateProduct();

    public string Run(string fileName)
    {
        IImageDecoder product = CreateProduct();
        return product.Decode(fileName);
    }
}