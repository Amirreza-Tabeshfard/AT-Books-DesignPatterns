using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Products;

public sealed class SalesReportGenerator : IReportGenerator
{
    public string Generate(string period) => $"Sales report generated for: {period}";
}