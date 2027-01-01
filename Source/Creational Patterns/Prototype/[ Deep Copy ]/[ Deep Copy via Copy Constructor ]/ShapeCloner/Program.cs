public static class Program {
    public static void Main() {
        var original = new Shape();
        var copy = original.Clone();
        copy.Style.Color = "Red";
        Console.WriteLine($"Style shared: {ReferenceEquals(original.Style,copy.Style)}");
        Console.WriteLine("Original color: " + original.Style.Color);
    }
}
