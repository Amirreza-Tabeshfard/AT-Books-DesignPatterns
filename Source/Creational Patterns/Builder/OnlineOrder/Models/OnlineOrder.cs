namespace ATBooks.DesignPatterns.Creational.Builder.Models;

public sealed class OnlineOrder
{
    public string Customer { get; init; } = "Guest";
    public string Address { get; init; } = "Not provided";
    public List<string> Items { get; init; } = new();
    public bool GiftWrap { get; init; } = false;

    public override string ToString()
    {
        return $"Order for {Customer} at {Address}; Items: {string.Join(", ", Items)}; Gift wrap: {GiftWrap}";
    }
}