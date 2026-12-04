namespace ATBooks.DesignPatterns.Creational.Singleton;

public sealed class MemoryCache
{
    private static readonly Lazy<MemoryCache> _instance = new(() => new MemoryCache());
    public static MemoryCache Instance => _instance.Value;

    private MemoryCache() { }

    private readonly Dictionary<string, string> _values = new();
    public void Set(string key, string value) => _values[key] = value;
    public string? Get(string key) => _values.TryGetValue(key, out var value) ? value : null;

}