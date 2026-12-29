public sealed class AppLogger {
    private static volatile AppLogger? _instance;
    private static readonly object _gate = new();
    private readonly List<string> _entries = new List<string>();
    private AppLogger() {
    }
    public static AppLogger Instance {
        get {
            var current = _instance;
            if (current is not null) return current;
            lock (_gate) {
                current = _instance;
                if (current is null) _instance = current = new AppLogger();
            }
            return current;
        }
    }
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
        Console.WriteLine($"One instance: {ReferenceEquals(instance,AppLogger.Instance)}");
    }
}
