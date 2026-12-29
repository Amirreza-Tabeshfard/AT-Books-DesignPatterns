public interface IPrototype<T> {
    T Clone();
}

public abstract class Shape : IPrototype<Shape> {
    public int X {
        get;
        set;
    } = 10;
    public int Y {
        get;
        set;
    } = 20;
    public string Color {
        get;
        set;
    } = "Blue";
    public abstract Shape Clone();
    protected Shape ShallowCopy() => (Shape) MemberwiseClone();
}

public sealed class Circle : Shape {
    public int Radius {
        get;
        set;
    } = 5;
    public override Shape Clone() => ShallowCopy();
}

public sealed class Rectangle : Shape {
    public int Width {
        get;
        set;
    } = 8;
    public int Height {
        get;
        set;
    } = 4;
    public override Shape Clone() => ShallowCopy();
}

public static class Program {
    public static void Main() {
        Shape original = new Circle();
        Shape copy = original.Clone();
        Console.WriteLine(original.GetType().Name + " -> " + copy.GetType().Name);
        Console.WriteLine($"Different instances: {!ReferenceEquals(original,copy)}");
    }
}
