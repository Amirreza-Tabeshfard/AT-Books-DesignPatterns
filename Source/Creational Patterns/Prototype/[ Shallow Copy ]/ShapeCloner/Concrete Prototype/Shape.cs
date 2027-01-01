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
