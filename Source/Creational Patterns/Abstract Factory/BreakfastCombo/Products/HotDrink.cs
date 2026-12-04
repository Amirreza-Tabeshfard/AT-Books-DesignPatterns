using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Products;

public sealed class HotDrink(string family) : IHotDrink
{
    public string Describe() => $"{family} HotDrink";
}