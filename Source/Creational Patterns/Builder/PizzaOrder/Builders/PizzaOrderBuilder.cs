using ATBooks.DesignPatterns.Creational.Builder.Models;
namespace ATBooks.DesignPatterns.Creational.Builder.Builders;

public sealed class PizzaOrderBuilder : IPizzaOrderBuilder
{
    private string _size = "Medium";
    private string _crust = "Regular";
    private List<string> _toppings = new();
    private bool _extraCheese = false;

    public IPizzaOrderBuilder WithSize(string size)
    {
        _size = size;
        return this;
    }

    public IPizzaOrderBuilder WithCrust(string crust)
    {
        _crust = crust;
        return this;
    }

    public IPizzaOrderBuilder AddTopping(string topping)
    {
        _toppings.Add(topping);
        return this;
    }

    public IPizzaOrderBuilder AddExtraCheese()
    {
        _extraCheese = true;
        return this;
    }

    public PizzaOrder Build() => new()
    {
            Size = _size,
            Crust = _crust,
            Toppings = new(_toppings),
            ExtraCheese = _extraCheese
    };
}