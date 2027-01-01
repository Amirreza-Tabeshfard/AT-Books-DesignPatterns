public sealed class AppLogger {
    private static AppLogger? _instance;
    private static readonly object _gate = new();
    private readonly List<string> _entries = new List<string>();
    private AppLogger() {
    }
    public static AppLogger Instance {
        get {
            lock (_gate) {
                return _instance ??= new AppLogger();
            }
        }
    }
    public void Log(string message) {
        _entries.Add(message);
        Console.WriteLine("[LOG] " + message);
    }
    public int Count => _entries.Count;
}
