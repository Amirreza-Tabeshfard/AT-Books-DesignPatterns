using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
using ATBooks.DesignPatterns.Creational.FactoryMethod.Products;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

public sealed class InventoryReportCreator : ReportCreator
{
    protected override IReportGenerator CreateProduct() => new InventoryReportGenerator();
}