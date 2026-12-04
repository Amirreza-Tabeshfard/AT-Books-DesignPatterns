namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;

public interface IImageDecoder
{
    string Decode(string fileName);
}