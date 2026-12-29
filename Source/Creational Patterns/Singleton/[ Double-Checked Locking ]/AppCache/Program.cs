public sealed class AppCache {
    private static volatile AppCache? _instance;
    private static readonly object _gate = new();
    private readonly Dictionary<string, string> _items = new Dictionary<string, string>();
    private AppCache() {
    }
    public static AppCache Instance {
        get {
            var current = _instance;
            if (current is not null) return current;
            lock (_gate) {
                current = _instance;
                if (current is null) _instance = current = new AppCache();
            }
            return current;
        }
    }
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
