using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Products;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

public sealed class TraditionalBreakfastFactory : IBreakfastFactory
{
    public IHotDrink CreateHotDrink() => new HotDrink("Traditional");
    public IBreakfastMeal CreateBreakfastMeal() => new BreakfastMeal("Traditional");
}