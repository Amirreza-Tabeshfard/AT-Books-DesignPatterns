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

public static class Program {
    public static void Main() {
        var mainThreadInstance = AppLogger.Instance;
        var instance = mainThreadInstance;
        instance.Log("Application started");
        Console.WriteLine("Entries: " + instance.Count);
        AppLogger? workerThreadInstance = null;
        var worker = new Thread(() => workerThreadInstance = AppLogger.Instance);
        worker.Start();
        worker.Join();
        Console.WriteLine($"Same object across two threads: {ReferenceEquals(mainThreadInstance, workerThreadInstance)}");
        Console.WriteLine("Thread-local instances are intentionally different.");
    }
}
