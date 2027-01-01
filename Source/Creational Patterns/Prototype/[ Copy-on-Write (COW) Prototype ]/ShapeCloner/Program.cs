public static class Program {
    public static void Main() {
        var original = new Shape();
        var copy = original.Clone();
        copy.MoveTo(40, 50);
        copy.ChangeColor("Red");
        Console.WriteLine("Original: " + original.Describe());
        Console.WriteLine("Copy: " + copy.Describe());
    }
}
