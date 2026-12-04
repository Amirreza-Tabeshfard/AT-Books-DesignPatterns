using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Products;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

public sealed class HealthyBreakfastFactory : IBreakfastFactory
{
    public IHotDrink CreateHotDrink() => new HotDrink("Healthy");
    public IBreakfastMeal CreateBreakfastMeal() => new BreakfastMeal("Healthy");
}