using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Products;

public sealed class InventoryReportGenerator : IReportGenerator
{
    public string Generate(string period) => $"Inventory report generated for: {period}";
}