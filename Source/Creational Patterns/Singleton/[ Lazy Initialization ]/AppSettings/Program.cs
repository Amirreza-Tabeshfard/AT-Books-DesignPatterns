public static class Program {
    public static void Main() {
        var instance = AppSettings.Instance;
        instance.Set("theme", "dark");
        Console.WriteLine("Theme: " + instance.Get("theme"));
        Console.WriteLine($"Created on first access: {ReferenceEquals(instance,AppSettings.Instance)}");
    }
}
