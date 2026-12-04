namespace ATBooks.DesignPatterns.Creational.Singleton;

public sealed class StoreInventory
{
    private static readonly Lazy<StoreInventory> _instance = new(() => new StoreInventory());
    public static StoreInventory Instance => _instance.Value;

    private StoreInventory() { }

    private readonly Dictionary<string, int> _stock = new() { ["Book"] = 5, ["Pen"] = 20 };
    public int GetStock(string item) => _stock.TryGetValue(item, out var count) ? count : 0;
    public void AddStock(string item, int count) => _stock[item] = GetStock(item) + count;
}