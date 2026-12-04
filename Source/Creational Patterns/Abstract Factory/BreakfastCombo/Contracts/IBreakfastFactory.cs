namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;

public interface IBreakfastFactory
{
    IHotDrink CreateHotDrink();
    IBreakfastMeal CreateBreakfastMeal();
}