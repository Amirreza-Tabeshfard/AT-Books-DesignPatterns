public sealed class AppSettings {
    private static volatile AppSettings? _instance;
    private static readonly object _gate = new();
    private readonly Dictionary<string, string> _values = new Dictionary<string, string> {
        ["theme"] = "light"
    };
    private AppSettings() {
    }
    public static AppSettings Instance {
        get {
            var current = _instance;
            if (current is not null) return current;
            lock (_gate) {
                current = _instance;
                if (current is null) _instance = current = new AppSettings();
            }
            return current;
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
        Console.WriteLine($"One instance: {ReferenceEquals(instance,AppSettings.Instance)}");
    }
}
