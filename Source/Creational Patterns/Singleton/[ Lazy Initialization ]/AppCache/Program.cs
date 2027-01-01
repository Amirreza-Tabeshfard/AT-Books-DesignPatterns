public static class Program {
    public static void Main() {
        var instance = AppCache.Instance;
        instance.Set("theme", "dark");
        Console.WriteLine(instance.Get("theme"));
        Console.WriteLine($"Created on first access: {ReferenceEquals(instance,AppCache.Instance)}");
    }
}
