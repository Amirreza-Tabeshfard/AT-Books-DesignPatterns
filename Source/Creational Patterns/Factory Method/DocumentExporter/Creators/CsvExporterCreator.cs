using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
using ATBooks.DesignPatterns.Creational.FactoryMethod.Products;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

public sealed class CsvExporterCreator : DocumentExporterCreator
{
    protected override IDocumentExporter CreateProduct() => new CsvDocumentExporter();
}