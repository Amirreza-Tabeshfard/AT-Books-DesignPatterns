using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Products;

public sealed class PetFood(string family) : IPetFood
{
    public string Describe() => $"{family} PetFood";
}