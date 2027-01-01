public static class Program {
    public static void Main() {
        Document original = new();
        Document copy = original.Clone();
        copy.Metadata.Author = "Copy Author";
        copy.Tags.Add("Prototype");
        Console.WriteLine($"Metadata shared: {ReferenceEquals(original.Metadata, copy.Metadata)}");
        Console.WriteLine($"Tags shared: {ReferenceEquals(original.Tags, copy.Tags)}");
        Console.WriteLine($"Original author remains: {original.Metadata.Author}");
    }
}
