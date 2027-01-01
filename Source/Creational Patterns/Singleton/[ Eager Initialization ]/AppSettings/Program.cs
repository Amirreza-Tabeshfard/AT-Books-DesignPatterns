public static class Program {
    public static void Main() {
        var instance = AppSettings.Instance;
        instance.Set("theme", "dark");
        Console.WriteLine("Theme: " + instance.Get("theme"));
        Console.WriteLine($"One instance: {ReferenceEquals(instance,AppSettings.Instance)}");
    }
}
