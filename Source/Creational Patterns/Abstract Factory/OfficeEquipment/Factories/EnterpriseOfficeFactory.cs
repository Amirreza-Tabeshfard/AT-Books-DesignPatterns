using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Products;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

public sealed class EnterpriseOfficeFactory : IOfficeEquipmentFactory
{
    public IPrinter CreatePrinter() => new Printer("Enterprise");
    public IScanner CreateScanner() => new Scanner("Enterprise");
}