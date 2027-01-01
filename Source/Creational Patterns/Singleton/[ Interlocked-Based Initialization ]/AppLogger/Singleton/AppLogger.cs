public sealed class AppLogger {
    private static AppLogger? _instance;
    private readonly List<string> _entries = new List<string>();
    private AppLogger() {
    }
    public static AppLogger Instance {
        get {
            var current = Volatile.Read(ref _instance);
            if (current is not null) return current;
            var candidate = new AppLogger();
            return Interlocked.CompareExchange(ref _instance, candidate, null) ?? candidate;
        }
    }
    public void Log(string message) {
        _entries.Add(message);
        Console.WriteLine("[LOG] " + message);
    }
    public int Count => _entries.Count;
}
