public sealed record Rectangle(string Color, int X, int Y, int Width, int Height) : Shape(Color, X, Y) {
    public override Shape CreateCopy() => this with {
    };
}
