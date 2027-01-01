public sealed class AppCache {
    private static AppCache? _instance;
    private static readonly object _gate = new();
    private readonly Dictionary<string, string> _items = new Dictionary<string, string>();
    private AppCache() {
    }
    public static AppCache Instance {
        get {
            lock (_gate) {
                return _instance ??= new AppCache();
            }
        }
    }
    public void Set(string key, string value) => _items[key] = value;
    public string? Get(string key) => _items.TryGetValue(key, out var value) ? value : null;
}
