public sealed class AppLogger {
    private readonly List<string> _entries = new List<string>();
    public void Log(string message) {
        _entries.Add(message);
        Console.WriteLine("[LOG] " + message);
    }
    public int Count => _entries.Count;
}
