public static class Program {
    public static void Main() {
        var mainThreadInstance = AppCache.Instance;
        var instance = mainThreadInstance;
        instance.Set("theme", "dark");
        Console.WriteLine(instance.Get("theme"));
        AppCache? workerThreadInstance = null;
        var worker = new Thread(() => workerThreadInstance = AppCache.Instance);
        worker.Start();
        worker.Join();
        Console.WriteLine($"Same object across two threads: {ReferenceEquals(mainThreadInstance, workerThreadInstance)}");
        Console.WriteLine("Thread-local instances are intentionally different.");
    }
}
