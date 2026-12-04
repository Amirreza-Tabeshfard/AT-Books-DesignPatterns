using ATBooks.DesignPatterns.Creational.Builder.Models;
namespace ATBooks.DesignPatterns.Creational.Builder.Builders;

public interface IBurgerMealBuilder
{
    IBurgerMealBuilder WithBun(string bun);
    IBurgerMealBuilder WithPatty(string patty);
    IBurgerMealBuilder AddCheese();
    IBurgerMealBuilder AddTopping(string topping);
    IBurgerMealBuilder WithSide(string side);
    BurgerMeal Build();
}