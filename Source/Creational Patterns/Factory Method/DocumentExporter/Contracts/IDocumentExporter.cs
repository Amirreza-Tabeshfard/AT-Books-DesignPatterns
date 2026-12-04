namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;

public interface IDocumentExporter
{
    string Export(string documentName);
}