namespace ATBooks.DesignPatterns.Creational.Builder.Models;

public sealed class PizzaOrder
{
    public string Size { get; init; } = "Medium";
    public string Crust { get; init; } = "Regular";
    public List<string> Toppings { get; init; } = new();
    public bool ExtraCheese { get; init; } = false;

    public override string ToString()
    {
        return $"Pizza: {Size}, {Crust} crust; Toppings: {string.Join(", ", Toppings)}; Extra cheese: {ExtraCheese}";
    }
}