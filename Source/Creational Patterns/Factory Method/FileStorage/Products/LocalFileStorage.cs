using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Products;

public sealed class LocalFileStorage : IFileStorage
{
    public string Save(string fileName) => $"File saved locally: {fileName}";
}