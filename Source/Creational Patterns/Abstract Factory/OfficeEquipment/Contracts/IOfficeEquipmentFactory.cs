namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;

public interface IOfficeEquipmentFactory
{
    IPrinter CreatePrinter();
    IScanner CreateScanner();
}