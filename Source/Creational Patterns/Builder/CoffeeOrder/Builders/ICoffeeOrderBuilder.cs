using ATBooks.DesignPatterns.Creational.Builder.Models;
namespace ATBooks.DesignPatterns.Creational.Builder.Builders;

public interface ICoffeeOrderBuilder
{
    ICoffeeOrderBuilder WithSize(string size);
    ICoffeeOrderBuilder WithMilk(string milk);
    ICoffeeOrderBuilder WithSugar(int teaspoons);
    ICoffeeOrderBuilder AddExtraShot();
    CoffeeOrder Build();
}