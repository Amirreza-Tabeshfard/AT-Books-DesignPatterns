public static class Program {
    public static void Main() {
        var mainThreadInstance = AppSettings.Instance;
        var instance = mainThreadInstance;
        instance.Set("theme", "dark");
        Console.WriteLine("Theme: " + instance.Get("theme"));
        AppSettings? workerThreadInstance = null;
        var worker = new Thread(() => workerThreadInstance = AppSettings.Instance);
        worker.Start();
        worker.Join();
        Console.WriteLine($"Same object across two threads: {ReferenceEquals(mainThreadInstance, workerThreadInstance)}");
        Console.WriteLine("Thread-local instances are intentionally different.");
    }
}
