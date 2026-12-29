public sealed class AppSettings {
    private static AppSettings? _instance;
    private static readonly SemaphoreSlim _semaphore = new(1, 1);
    private readonly Dictionary<string, string> _values = new Dictionary<string, string> {
        ["theme"] = "light"
    };
    private AppSettings() {
    }
    public static async Task<AppSettings> GetInstanceAsync() {
        if (_instance is not null) return _instance;
        await _semaphore.WaitAsync();
        try {
            return _instance ??= new AppSettings();
        } finally {
            _semaphore.Release();
        }
    }
    public void Set(string key, string value) => _values[key] = value;
    public string? Get(string key) => _values.TryGetValue(key, out var value) ? value : null;
}

public static class Program {
    public static async Task Main() {
        var instance = await AppSettings.GetInstanceAsync();
        instance.Set("theme", "dark");
        Console.WriteLine("Theme: " + instance.Get("theme"));
        Console.WriteLine($"One instance: {ReferenceEquals(instance,await AppSettings.GetInstanceAsync())}");
    }
}
