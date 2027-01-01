public sealed class AppLogger {
    private static readonly AppLogger _instance;
    private readonly List<string> _entries = new List<string>();
    static AppLogger() {
        _instance = new AppLogger();
    }
    private AppLogger() {
    }
    public static AppLogger Instance => _instance;
    public void Log(string message) {
        _entries.Add(message);
        Console.WriteLine("[LOG] " + message);
    }
    public int Count => _entries.Count;
}
