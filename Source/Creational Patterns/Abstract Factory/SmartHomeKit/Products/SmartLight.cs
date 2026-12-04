using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Products;

public sealed class SmartLight(string family) : ISmartLight
{
    public string Describe() => $"{family} SmartLight";
}