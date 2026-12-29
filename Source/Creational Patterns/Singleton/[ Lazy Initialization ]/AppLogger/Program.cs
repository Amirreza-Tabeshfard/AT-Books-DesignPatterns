public sealed class AppLogger {
    private static readonly Lazy<AppLogger> _lazy = new(() => new AppLogger(), LazyThreadSafetyMode.ExecutionAndPublication);
    private readonly List<string> _entries = new List<string>();
    private AppLogger() {
    }
    public static AppLogger Instance => _lazy.Value;
    public void Log(string message) {
        _entries.Add(message);
        Console.WriteLine("[LOG] " + message);
    }
    public int Count => _entries.Count;
}

public static class Program {
    public static void Main() {
        var instance = AppLogger.Instance;
        instance.Log("Application started");
        Console.WriteLine("Entries: " + instance.Count);
        Console.WriteLine($"Created on first access: {ReferenceEquals(instance,AppLogger.Instance)}");
    }
}
