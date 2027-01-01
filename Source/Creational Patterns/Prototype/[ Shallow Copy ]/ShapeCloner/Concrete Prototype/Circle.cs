public sealed class Circle : Shape {
    public int Radius {
        get;
        set;
    } = 5;
    public override Shape Clone() => ShallowCopy();
}
