using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Products;

public sealed class Engine(string family) : IEngine
{
    public string Describe() => $"{family} Engine";
}