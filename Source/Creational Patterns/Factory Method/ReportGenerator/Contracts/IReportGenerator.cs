namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;

public interface IReportGenerator
{
    string Generate(string period);
}