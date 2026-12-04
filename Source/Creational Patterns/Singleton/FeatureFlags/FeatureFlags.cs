namespace ATBooks.DesignPatterns.Creational.Singleton;

public sealed class FeatureFlags
{
    private static readonly Lazy<FeatureFlags> _instance = new(() => new FeatureFlags());
    public static FeatureFlags Instance => _instance.Value;

    private FeatureFlags() { }

    private readonly Dictionary<string, bool> _flags = new();
    public void Enable(string feature) => _flags[feature] = true;
    public bool IsEnabled(string feature) => _flags.TryGetValue(feature, out var enabled) && enabled;

}