public sealed class ShapeData {
    public string Kind = "Circle";
    public string Color = "Blue";
    public int X = 10;
    public int Y = 20;
    public ShapeData DeepCopy() => new() {
        Kind = Kind, Color = Color, X = X, Y = Y
    };
}
