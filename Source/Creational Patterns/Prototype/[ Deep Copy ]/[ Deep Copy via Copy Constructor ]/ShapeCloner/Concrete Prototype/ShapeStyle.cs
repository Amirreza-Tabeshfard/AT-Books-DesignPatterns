public sealed class ShapeStyle {
    public string Color {
        get;
        set;
    }
    public ShapeStyle(string color) => Color = color;
    public ShapeStyle(ShapeStyle source) => Color = source.Color;
}
