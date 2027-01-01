public static class Program {
    public static void Main() {
        var instance = AppLogger.Instance;
        instance.Log("Application started");
        Console.WriteLine("Entries: " + instance.Count);
        Console.WriteLine($"Created on first access: {ReferenceEquals(instance,AppLogger.Instance)}");
    }
}
