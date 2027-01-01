public static class Program {
    public static void Main() {
        var original = new GameCharacter();
        var copy = original.Clone();
        copy.AddItem("Potion");
        Console.WriteLine("Original: " + original.Describe());
        Console.WriteLine("Copy: " + copy.Describe());
    }
}
