using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Products;

public sealed class PdfDocumentExporter : IDocumentExporter
{
    public string Export(string documentName) => $"PDF export created: {documentName}";
}