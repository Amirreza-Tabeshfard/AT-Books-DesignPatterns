using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Products;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

public sealed class HomeOfficeFactory : IOfficeEquipmentFactory
{
    public IPrinter CreatePrinter() => new Printer("Home");
    public IScanner CreateScanner() => new Scanner("Home");
}