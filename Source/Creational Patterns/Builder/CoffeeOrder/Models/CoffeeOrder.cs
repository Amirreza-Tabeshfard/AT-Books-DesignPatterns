namespace ATBooks.DesignPatterns.Creational.Builder.Models;

public sealed class CoffeeOrder
{
    public string Size { get; init; } = "Medium";
    public string Milk { get; init; } = "No milk";
    public int Sugar { get; init; } = 0;
    public bool ExtraShot { get; init; } = false;

    public override string ToString()
    {
        return $"Coffee: {Size}, Milk: {Milk}, Sugar: {Sugar}, Extra shot: {ExtraShot}";
    }
}