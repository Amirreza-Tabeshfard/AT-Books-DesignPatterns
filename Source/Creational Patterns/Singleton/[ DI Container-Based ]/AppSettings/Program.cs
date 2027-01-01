public static class Program {
    public static void Main() {
        var container = new SimpleContainer();
        container.AddSingleton(() => new AppSettings());
        var first = container.GetRequiredService<AppSettings>();
        var second = container.GetRequiredService<AppSettings>();
        Console.WriteLine($"Same container-managed instance: {ReferenceEquals(first, second)}");
        new AppSettingsClient(first).Run();
    }
}
