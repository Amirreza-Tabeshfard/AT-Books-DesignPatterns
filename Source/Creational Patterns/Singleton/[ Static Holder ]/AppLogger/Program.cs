public sealed class AppLogger {
    private readonly List<string> _entries = new List<string>();
    private AppLogger() {
    }
    private static class Holder {
        internal static readonly AppLogger Instance = new();
    }
    public static AppLogger Instance => Holder.Instance;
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
