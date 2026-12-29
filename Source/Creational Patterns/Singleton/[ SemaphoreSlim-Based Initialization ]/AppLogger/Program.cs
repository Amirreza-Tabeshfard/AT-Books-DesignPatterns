public sealed class AppLogger {
    private static AppLogger? _instance;
    private static readonly SemaphoreSlim _semaphore = new(1, 1);
    private readonly List<string> _entries = new List<string>();
    private AppLogger() {
    }
    public static async Task<AppLogger> GetInstanceAsync() {
        if (_instance is not null) return _instance;
        await _semaphore.WaitAsync();
        try {
            return _instance ??= new AppLogger();
        } finally {
            _semaphore.Release();
        }
    }
    public void Log(string message) {
        _entries.Add(message);
        Console.WriteLine("[LOG] " + message);
    }
    public int Count => _entries.Count;
}

public static class Program {
    public static async Task Main() {
        var instance = await AppLogger.GetInstanceAsync();
        instance.Log("Application started");
        Console.WriteLine("Entries: " + instance.Count);
        Console.WriteLine($"One instance: {ReferenceEquals(instance,await AppLogger.GetInstanceAsync())}");
    }
}
