public static class Program {
    public static void Main() {
        Document original = new();
        Document copy = original.Clone();
        copy.Title = "Copied Guide";
        copy.Metadata.Author = "New Author";
        copy.Tags.Add("Prototype");
        Console.WriteLine($"Different root objects: {!ReferenceEquals(original, copy)}");
        Console.WriteLine($"Shared Metadata: {ReferenceEquals(original.Metadata, copy.Metadata)}");
        Console.WriteLine($"Shared Tags: {ReferenceEquals(original.Tags, copy.Tags)}");
        Console.WriteLine("The root is copied, but nested references remain shared.");
    }
}
