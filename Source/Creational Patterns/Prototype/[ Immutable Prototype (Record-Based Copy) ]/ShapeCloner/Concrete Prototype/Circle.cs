public sealed record Circle(string Color, int X, int Y, int Radius) : Shape(Color, X, Y) {
    public override Shape CreateCopy() => this with {
    };
}
