public sealed class AppCache {
    private static readonly ThreadLocal<AppCache> _instances = new(() => new AppCache());
    private readonly Dictionary<string, string> _items = new Dictionary<string, string>();
    private AppCache() {
    }
    public static AppCache Instance => _instances.Value!;
    public void Set(string key, string value) => _items[key] = value;
    public string? Get(string key) => _items.TryGetValue(key, out var value) ? value : null;
}
