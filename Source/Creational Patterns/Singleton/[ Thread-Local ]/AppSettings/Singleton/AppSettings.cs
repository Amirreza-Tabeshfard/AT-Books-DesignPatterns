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
