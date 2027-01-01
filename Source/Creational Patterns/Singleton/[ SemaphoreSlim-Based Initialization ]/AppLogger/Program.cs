public static class Program {
    public static async Task Main() {
        var instance = await AppLogger.GetInstanceAsync();
        instance.Log("Application started");
        Console.WriteLine("Entries: " + instance.Count);
        Console.WriteLine($"One instance: {ReferenceEquals(instance,await AppLogger.GetInstanceAsync())}");
    }
}
