public static class Program {
    public static async Task Main() {
        var instance = await AppCache.GetInstanceAsync();
        instance.Set("theme", "dark");
        Console.WriteLine(instance.Get("theme"));
        Console.WriteLine($"One instance: {ReferenceEquals(instance,await AppCache.GetInstanceAsync())}");
    }
}
