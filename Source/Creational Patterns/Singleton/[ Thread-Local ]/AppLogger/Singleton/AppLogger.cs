public sealed class AppLogger {
    private static readonly ThreadLocal<AppLogger> _instances = new(() => new AppLogger());
    private readonly List<string> _entries = new List<string>();
    private AppLogger() {
    }
    public static AppLogger Instance => _instances.Value!;
    public void Log(string message) {
        _entries.Add(message);
        Console.WriteLine("[LOG] " + message);
    }
    public int Count => _entries.Count;
}
