public static class Program {
    public static void Main() {
        Document original = new("Creational Patterns", new("A. Reader", "1.0"), "Education");
        Document copy = original.CreateCopy() with {
            Title = "Copied Guide"
        };
        Console.WriteLine(original.Title + " -> " + copy.Title);
        Console.WriteLine($"Distinct instances: {!ReferenceEquals(original, copy)}");
    }
}
