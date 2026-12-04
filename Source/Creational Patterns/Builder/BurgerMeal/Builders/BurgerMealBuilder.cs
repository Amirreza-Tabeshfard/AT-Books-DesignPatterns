using ATBooks.DesignPatterns.Creational.Builder.Models;
namespace ATBooks.DesignPatterns.Creational.Builder.Builders;

public sealed class BurgerMealBuilder : IBurgerMealBuilder
{
    private string _bun = "Sesame";
    private string _patty = "Beef";
    private bool _cheese = false;
    private List<string> _toppings = new();
    private string _side = "Fries";

    public IBurgerMealBuilder WithBun(string bun)
    {
        _bun = bun;
        return this;
    }

    public IBurgerMealBuilder WithPatty(string patty)
    {
        _patty = patty;
        return this;
    }

    public IBurgerMealBuilder AddCheese()
    {
        _cheese = true;
        return this;
    }

    public IBurgerMealBuilder AddTopping(string topping)
    {
        _toppings.Add(topping);
        return this;
    }

    public IBurgerMealBuilder WithSide(string side)
    {
        _side = side;
        return this;
    }

    public BurgerMeal Build() => new()
    {
            Bun = _bun,
            Patty = _patty,
            Cheese = _cheese,
            Toppings = new(_toppings),
            Side = _side
    };
}