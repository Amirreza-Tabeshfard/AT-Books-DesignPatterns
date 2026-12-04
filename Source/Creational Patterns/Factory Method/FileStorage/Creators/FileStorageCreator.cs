using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

public abstract class FileStorageCreator
{
    protected abstract IFileStorage CreateProduct();

    public string Run(string fileName)
    {
        IFileStorage product = CreateProduct();
        return product.Save(fileName);
    }
}