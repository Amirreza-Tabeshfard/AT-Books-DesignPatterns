public static class Program {
    public static void Main() {
        var original = new Document();
        var copy = original.Clone();
        copy.AddTag("Prototype");
        Console.WriteLine("Original: " + original.Describe());
        Console.WriteLine("Copy: " + copy.Describe());
    }
}
