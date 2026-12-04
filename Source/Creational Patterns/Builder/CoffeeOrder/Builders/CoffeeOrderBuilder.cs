using ATBooks.DesignPatterns.Creational.Builder.Models;
namespace ATBooks.DesignPatterns.Creational.Builder.Builders;

public sealed class CoffeeOrderBuilder : ICoffeeOrderBuilder
{
    private string _size = "Medium";
    private string _milk = "No milk";
    private int _sugar = 0;
    private bool _extraShot = false;

    public ICoffeeOrderBuilder WithSize(string size)
    {
        _size = size;
        return this;
    }

    public ICoffeeOrderBuilder WithMilk(string milk)
    {
        _milk = milk;
        return this;
    }

    public ICoffeeOrderBuilder WithSugar(int teaspoons)
    {
        _sugar = teaspoons;
        return this;
    }

    public ICoffeeOrderBuilder AddExtraShot()
    {
        _extraShot = true;
        return this;
    }

    public CoffeeOrder Build() => new()
    {
            Size = _size,
            Milk = _milk,
            Sugar = _sugar,
            ExtraShot = _extraShot
    };
}