public static class Program {
    public static void Main() {
        var original = new Shape();
        var copy = original.Clone();
        copy.Color = "Red";
        Console.WriteLine($"Deep copy: {!ReferenceEquals(original,copy)}");
        Console.WriteLine("Original color: " + original.Color);
    }
}
