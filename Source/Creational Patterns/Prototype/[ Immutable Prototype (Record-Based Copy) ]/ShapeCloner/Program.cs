public static class Program {
    public static void Main() {
        Shape original = new Circle("Blue", 10, 20, 5);
        Shape copy = original.CreateCopy();
        Console.WriteLine(original);
        Console.WriteLine(copy);
        Console.WriteLine($"Same runtime type: {original.GetType()==copy.GetType()}");
    }
}
