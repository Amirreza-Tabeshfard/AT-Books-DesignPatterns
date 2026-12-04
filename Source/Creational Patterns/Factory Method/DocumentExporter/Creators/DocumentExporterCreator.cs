using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

public abstract class DocumentExporterCreator
{
    protected abstract IDocumentExporter CreateProduct();

    public string Run(string documentName)
    {
        IDocumentExporter product = CreateProduct();
        return product.Export(documentName);
    }
}