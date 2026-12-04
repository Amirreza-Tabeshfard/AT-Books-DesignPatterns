namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;

public interface IBreakfastMeal
{
    string DescribeWith(IHotDrink relatedProduct);
}