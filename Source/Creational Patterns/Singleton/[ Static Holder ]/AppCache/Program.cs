public sealed class AppCache {
    private readonly Dictionary<string, string> _items = new Dictionary<string, string>();
    private AppCache() {
    }
    private static class Holder {
        internal static readonly AppCache Instance = new();
    }
    public static AppCache Instance => Holder.Instance;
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
