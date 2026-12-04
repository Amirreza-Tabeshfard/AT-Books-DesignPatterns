using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Products;

public sealed class BreakfastMeal(string family) : IBreakfastMeal
{
    public string DescribeWith(IHotDrink relatedProduct) =>
        $"{family} BreakfastMeal with {relatedProduct.Describe()}";
}