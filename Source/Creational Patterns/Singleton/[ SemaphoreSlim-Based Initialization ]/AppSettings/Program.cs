public static class Program {
    public static async Task Main() {
        var instance = await AppSettings.GetInstanceAsync();
        instance.Set("theme", "dark");
        Console.WriteLine("Theme: " + instance.Get("theme"));
        Console.WriteLine($"One instance: {ReferenceEquals(instance,await AppSettings.GetInstanceAsync())}");
    }
}
