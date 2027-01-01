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
