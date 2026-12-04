using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Products;

public sealed class CsvDocumentExporter : IDocumentExporter
{
    public string Export(string documentName) => $"CSV export created: {documentName}";
}