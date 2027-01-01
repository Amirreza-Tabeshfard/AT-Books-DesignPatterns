public static class Program {
    public static void Main() {
        Shape original = new Circle();
        Shape copy = original.Clone();
        Console.WriteLine(original.GetType().Name + " -> " + copy.GetType().Name);
        Console.WriteLine($"Different instances: {!ReferenceEquals(original,copy)}");
    }
}
