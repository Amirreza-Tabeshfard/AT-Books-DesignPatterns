public sealed class AppCache {
    private readonly Dictionary<string, string> _items = new Dictionary<string, string>();
    public void Set(string key, string value) => _items[key] = value;
    public string? Get(string key) => _items.TryGetValue(key, out var value) ? value : null;
}
