public sealed class AppCache {
    private static AppCache? _instance;
    private readonly Dictionary<string, string> _items = new Dictionary<string, string>();
    private AppCache() {
    }
    public static AppCache Instance {
        get {
            var current = Volatile.Read(ref _instance);
            if (current is not null) return current;
            var candidate = new AppCache();
            return Interlocked.CompareExchange(ref _instance, candidate, null) ?? candidate;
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
        Console.WriteLine($"One published instance: {ReferenceEquals(instance,AppCache.Instance)}");
    }
}
