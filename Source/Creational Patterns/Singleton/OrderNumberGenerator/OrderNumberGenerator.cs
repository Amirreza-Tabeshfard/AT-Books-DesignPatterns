namespace ATBooks.DesignPatterns.Creational.Singleton;

public sealed class OrderNumberGenerator
{
    private static readonly Lazy<OrderNumberGenerator> _instance = new(() => new OrderNumberGenerator());
    public static OrderNumberGenerator Instance => _instance.Value;

    private OrderNumberGenerator() { }

    private int _lastNumber = 1000;
    public int Next() => ++_lastNumber;

}