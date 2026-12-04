using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Products;

public sealed class CloudFileStorage : IFileStorage
{
    public string Save(string fileName) => $"File saved to cloud storage: {fileName}";
}