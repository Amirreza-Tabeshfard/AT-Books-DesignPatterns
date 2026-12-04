using ATBooks.DesignPatterns.Creational.Builder.Models;
namespace ATBooks.DesignPatterns.Creational.Builder.Builders;

public interface IPizzaOrderBuilder
{
    IPizzaOrderBuilder WithSize(string size);
    IPizzaOrderBuilder WithCrust(string crust);
    IPizzaOrderBuilder AddTopping(string topping);
    IPizzaOrderBuilder AddExtraCheese();
    PizzaOrder Build();
}