public sealed class AppCache {
    private static readonly ThreadLocal<AppCache> _instances = new(() => new AppCache());
    private readonly Dictionary<string, string> _items = new Dictionary<string, string>();
    private AppCache() {
    }
    public static AppCache Instance => _instances.Value!;
    public void Set(string key, string value) => _items[key] = value;
    public string? Get(string key) => _items.TryGetValue(key, out var value) ? value : null;
}

public static class Program {
    public static void Main() {
        var mainThreadInstance = AppCache.Instance;
        var instance = mainThreadInstance;
        instance.Set("theme", "dark");
        Console.WriteLine(instance.Get("theme"));
        AppCache? workerThreadInstance = null;
        var worker = new Thread(() => workerThreadInstance = AppCache.Instance);
        worker.Start();
        worker.Join();
        Console.WriteLine($"Same object across two threads: {ReferenceEquals(mainThreadInstance, workerThreadInstance)}");
        Console.WriteLine("Thread-local instances are intentionally different.");
    }
}
