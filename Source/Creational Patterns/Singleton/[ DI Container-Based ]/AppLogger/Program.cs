public static class Program {
    public static void Main() {
        var container = new SimpleContainer();
        container.AddSingleton(() => new AppLogger());
        var first = container.GetRequiredService<AppLogger>();
        var second = container.GetRequiredService<AppLogger>();
        Console.WriteLine($"Same container-managed instance: {ReferenceEquals(first, second)}");
        new AppLoggerClient(first).Run();
    }
}
