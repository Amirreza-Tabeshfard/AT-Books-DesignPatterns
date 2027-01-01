public static class Program {
    public static void Main() {
        var original = new GameCharacter("Knight", new(100, 3), "Warrior");
        var copy = original.CreateCopy() with {
            Name = "Clone Knight"
        };
        Console.WriteLine(original);
        Console.WriteLine(copy);
    }
}
