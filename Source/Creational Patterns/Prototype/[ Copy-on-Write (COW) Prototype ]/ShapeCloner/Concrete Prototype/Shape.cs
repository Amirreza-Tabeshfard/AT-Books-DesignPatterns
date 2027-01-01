public sealed class Shape {
    private readonly CopyOnWriteBox<ShapeData> _data;
    public Shape() : this(new CopyOnWriteBox<ShapeData>(new ShapeData())) {
    }
    private Shape(CopyOnWriteBox<ShapeData> data) => _data = data;
    public Shape Clone() => new(_data.Share());
    public void MoveTo(int x, int y) => _data.Mutate(v => v.DeepCopy(), v => {
        v.X = x; v.Y = y;
    });
    public void ChangeColor(string color) => _data.Mutate(v => v.DeepCopy(), v => v.Color = color);
    public string Describe() {
        var v = _data.Read();
        return $"{v.Color} {v.Kind} at ({v.X},{v.Y})";
    }
}
