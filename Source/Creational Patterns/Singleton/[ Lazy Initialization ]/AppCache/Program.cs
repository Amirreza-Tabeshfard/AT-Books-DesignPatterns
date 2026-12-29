public sealed class AppCache {
    private static readonly Lazy<AppCache> _lazy = new(() => new AppCache(), LazyThreadSafetyMode.ExecutionAndPublication);
    private readonly Dictionary<string, string> _items = new Dictionary<string, string>();
    private AppCache() {
    }
    public static AppCache Instance => _lazy.Value;
    public void Set(string key, string value) => _items[key] = value;
    public string? Get(string key) => _items.TryGetValue(key, out var value) ? value : null;
}

public static class Program {
    public static void Main() {
        var instance = AppCache.Instance;
        instance.Set("theme", "dark");
        Console.WriteLine(instance.Get("theme"));
        Console.WriteLine($"Created on first access: {ReferenceEquals(instance,AppCache.Instance)}");
    }
}
