public static class Program {
    public static void Main() {
        Document original = new();
        original.Metadata.Owner = original;
        Document copy = original.Clone();
        Console.WriteLine($"Cycle preserved in clone: {ReferenceEquals(copy, copy.Metadata.Owner)}");
        Console.WriteLine($"Clone is independent: {!ReferenceEquals(original, copy)}");
    }
}
