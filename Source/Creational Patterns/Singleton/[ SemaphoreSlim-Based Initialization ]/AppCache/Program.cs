public sealed class AppCache {
    private static AppCache? _instance;
    private static readonly SemaphoreSlim _semaphore = new(1, 1);
    private readonly Dictionary<string, string> _items = new Dictionary<string, string>();
    private AppCache() {
    }
    public static async Task<AppCache> GetInstanceAsync() {
        if (_instance is not null) return _instance;
        await _semaphore.WaitAsync();
        try {
            return _instance ??= new AppCache();
        } finally {
            _semaphore.Release();
        }
    }
    public void Set(string key, string value) => _items[key] = value;
    public string? Get(string key) => _items.TryGetValue(key, out var value) ? value : null;
}

public static class Program {
    public static async Task Main() {
        var instance = await AppCache.GetInstanceAsync();
        instance.Set("theme", "dark");
        Console.WriteLine(instance.Get("theme"));
        Console.WriteLine($"One instance: {ReferenceEquals(instance,await AppCache.GetInstanceAsync())}");
    }
}
