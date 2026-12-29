public sealed class AppCache {
    private static readonly AppCache _instance;
    private readonly Dictionary<string, string> _items = new Dictionary<string, string>();
    static AppCache() {
        _instance = new AppCache();
    }
    private AppCache() {
    }
    public static AppCache Instance => _instance;
    public void Set(string key, string value) => _items[key] = value;
    public string? Get(string key) => _items.TryGetValue(key, out var value) ? value : null;
}

public static class Program {
    public static void Main() {
        var instance = AppCache.Instance;
        instance.Set("theme", "dark");
        Console.WriteLine(instance.Get("theme"));
        Console.WriteLine($"One instance: {ReferenceEquals(instance,AppCache.Instance)}");
    }
}
