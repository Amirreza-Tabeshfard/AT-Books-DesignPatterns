public interface IPrototype<T> {
    T CreateCopy();
}

public abstract record Shape(string Color, int X, int Y) : IPrototype<Shape> {
    public abstract Shape CreateCopy();
}

public sealed record Circle(string Color, int X, int Y, int Radius) : Shape(Color, X, Y) {
    public override Shape CreateCopy() => this with {
    };
}

public sealed record Rectangle(string Color, int X, int Y, int Width, int Height) : Shape(Color, X, Y) {
    public override Shape CreateCopy() => this with {
    };
}

public static class Program {
    public static void Main() {
        Shape original = new Circle("Blue", 10, 20, 5);
        Shape copy = original.CreateCopy();
        Console.WriteLine(original);
        Console.WriteLine(copy);
        Console.WriteLine($"Same runtime type: {original.GetType()==copy.GetType()}");
    }
}
