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
