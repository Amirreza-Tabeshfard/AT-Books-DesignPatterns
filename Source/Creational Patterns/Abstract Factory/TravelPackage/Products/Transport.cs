using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Products;

public sealed class Transport(string family) : ITransport
{
    public string Describe() => $"{family} Transport";
}