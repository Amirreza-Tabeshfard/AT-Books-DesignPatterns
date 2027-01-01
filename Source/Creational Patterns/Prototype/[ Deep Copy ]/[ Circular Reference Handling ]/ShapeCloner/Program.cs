public static class Program {
    public static void Main() {
        var a = new Shape {
            Name = "Circle"
        };
        var b = new Shape {
            Name = "Rectangle"
        };
        a.LinkedShape = b;
        b.LinkedShape = a;
        var copy = a.Clone();
        Console.WriteLine($"Cycle preserved: {ReferenceEquals(copy,copy.LinkedShape!.LinkedShape)}");
    }
}
