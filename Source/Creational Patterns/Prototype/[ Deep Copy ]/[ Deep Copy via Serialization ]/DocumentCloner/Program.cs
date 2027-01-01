public static class Program {
    public static void Main() {
        Document original = new();
        Document copy = original.Clone();
        copy.Tags.Add("Prototype");
        copy.Metadata.Author = "Copy Author";
        Console.WriteLine($"Deep copy: {!ReferenceEquals(original.Tags, copy.Tags) && !ReferenceEquals(original.Metadata, copy.Metadata)}");
        Console.WriteLine("Original tag count: " + original.Tags.Count);
    }
}
