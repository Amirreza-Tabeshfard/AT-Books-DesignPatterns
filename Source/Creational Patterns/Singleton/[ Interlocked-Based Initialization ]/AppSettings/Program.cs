public sealed class AppSettings {
    private static AppSettings? _instance;
    private readonly Dictionary<string, string> _values = new Dictionary<string, string> {
        ["theme"] = "light"
    };
    private AppSettings() {
    }
    public static AppSettings Instance {
        get {
            var current = Volatile.Read(ref _instance);
            if (current is not null) return current;
            var candidate = new AppSettings();
            return Interlocked.CompareExchange(ref _instance, candidate, null) ?? candidate;
        }
    }
    public void Set(string key, string value) => _values[key] = value;
    public string? Get(string key) => _values.TryGetValue(key, out var value) ? value : null;
}

public static class Program {
    public static void Main() {
        var instance = AppSettings.Instance;
        instance.Set("theme", "dark");
        Console.WriteLine("Theme: " + instance.Get("theme"));
        Console.WriteLine($"One published instance: {ReferenceEquals(instance,AppSettings.Instance)}");
    }
}
