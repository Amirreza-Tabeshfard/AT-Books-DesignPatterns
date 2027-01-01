public static class Program {
    public static void Main() {
        var container = new SimpleContainer();
        container.AddSingleton(() => new AppCache());
        var first = container.GetRequiredService<AppCache>();
        var second = container.GetRequiredService<AppCache>();
        Console.WriteLine($"Same container-managed instance: {ReferenceEquals(first, second)}");
        new AppCacheClient(first).Run();
    }
}
