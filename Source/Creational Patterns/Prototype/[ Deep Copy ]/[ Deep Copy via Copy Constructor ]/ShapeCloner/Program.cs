public interface IPrototype<T> {
    T Clone();
}

public sealed class ShapeStyle {
    public string Color {
        get;
        set;
    }
    public ShapeStyle(string color) => Color = color;
    public ShapeStyle(ShapeStyle source) => Color = source.Color;
}

public sealed class Shape : IPrototype<Shape> {
    public int X {
        get;
        set;
    } = 10;
    public int Y {
        get;
        set;
    } = 20;
    public string Kind {
        get;
        set;
    } = "Circle";
    public ShapeStyle Style {
        get;
        set;
    } = new("Blue");
    private Shape(Shape source) {
        X = source.X;
        Y = source.Y;
        Kind = source.Kind;
        Style = new ShapeStyle(source.Style);
    }
    public Shape() {
    }
    public Shape Clone() => new(this);
}

public static class Program {
    public static void Main() {
        var original = new Shape();
        var copy = original.Clone();
        copy.Style.Color = "Red";
        Console.WriteLine($"Style shared: {ReferenceEquals(original.Style,copy.Style)}");
        Console.WriteLine("Original color: " + original.Style.Color);
    }
}
