public sealed class AppSettings {
    private static readonly AppSettings _instance;
    private readonly Dictionary<string, string> _values = new Dictionary<string, string> {
        ["theme"] = "light"
    };
    static AppSettings() {
        _instance = new AppSettings();
    }
    private AppSettings() {
    }
    public static AppSettings Instance => _instance;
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
