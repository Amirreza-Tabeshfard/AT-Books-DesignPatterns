using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Products;

public sealed class Controller(string family) : IController
{
    public string Describe() => $"{family} Controller";
}