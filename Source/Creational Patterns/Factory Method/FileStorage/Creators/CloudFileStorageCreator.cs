using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
using ATBooks.DesignPatterns.Creational.FactoryMethod.Products;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

public sealed class CloudFileStorageCreator : FileStorageCreator
{
    protected override IFileStorage CreateProduct() => new CloudFileStorage();
}