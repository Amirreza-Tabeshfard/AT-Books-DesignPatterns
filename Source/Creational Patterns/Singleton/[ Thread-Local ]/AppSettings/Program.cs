public sealed class AppSettings {
    private static readonly ThreadLocal<AppSettings> _instances = new(() => new AppSettings());
    private readonly Dictionary<string, string> _values = new Dictionary<string, string> {
        ["theme"] = "light"
    };
    private AppSettings() {
    }
    public static AppSettings Instance => _instances.Value!;
    public void Set(string key, string value) => _values[key] = value;
    public string? Get(string key) => _values.TryGetValue(key, out var value) ? value : null;
}

public static class Program {
    public static void Main() {
        var mainThreadInstance = AppSettings.Instance;
        var instance = mainThreadInstance;
        instance.Set("theme", "dark");
        Console.WriteLine("Theme: " + instance.Get("theme"));
        AppSettings? workerThreadInstance = null;
        var worker = new Thread(() => workerThreadInstance = AppSettings.Instance);
        worker.Start();
        worker.Join();
        Console.WriteLine($"Same object across two threads: {ReferenceEquals(mainThreadInstance, workerThreadInstance)}");
        Console.WriteLine("Thread-local instances are intentionally different.");
    }
}
