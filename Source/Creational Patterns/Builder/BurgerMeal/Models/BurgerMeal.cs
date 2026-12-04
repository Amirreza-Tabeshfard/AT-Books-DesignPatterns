namespace ATBooks.DesignPatterns.Creational.Builder.Models;

public sealed class BurgerMeal
{
    public string Bun { get; init; } = "Sesame";
    public string Patty { get; init; } = "Beef";
    public bool Cheese { get; init; } = false;
    public List<string> Toppings { get; init; } = new();
    public string Side { get; init; } = "Fries";

    public override string ToString()
    {
        return $"Burger with {Bun} bun and {Patty} patty; Cheese: {Cheese}; Toppings: {string.Join(", ", Toppings)}; Side: {Side}";
    }
}