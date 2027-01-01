public static class Program {
    public static void Main() {
        var instance = AppLogger.Instance;
        instance.Log("Application started");
        Console.WriteLine("Entries: " + instance.Count);
        Console.WriteLine($"One published instance: {ReferenceEquals(instance,AppLogger.Instance)}");
    }
}
