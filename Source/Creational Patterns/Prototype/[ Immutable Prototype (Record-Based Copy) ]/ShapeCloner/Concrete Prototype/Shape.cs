public abstract record Shape(string Color, int X, int Y) : IPrototype<Shape> {
    public abstract Shape CreateCopy();
}
