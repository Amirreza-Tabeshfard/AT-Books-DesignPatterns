public sealed class CopyOnWriteBox<T> where T : class {
    private sealed class Cell {
        public readonly object Gate = new();
        public T Value;
        public int Owners;
        public Cell(T value, int owners) {
            Value = value;
            Owners = owners;
        }
    }
    private Cell _cell;
    public CopyOnWriteBox(T value) => _cell = new Cell(value, 1);
    private CopyOnWriteBox(Cell cell) => _cell = cell;
    public CopyOnWriteBox<T> Share() {
        lock (_cell.Gate) {
            _cell.Owners++;
            return new CopyOnWriteBox<T>(_cell);
        }
    }
    public T Read() {
        lock (_cell.Gate) return _cell.Value;
    }
    public void Mutate(Func<T, T> deepCopy, Action<T> change) {
        Cell current = _cell;
        lock (current.Gate) {
            if (current.Owners > 1) {
                current.Owners--;
                _cell = new Cell(deepCopy(current.Value), 1);
                current = _cell;
            }
            change(current.Value);
        }
    }
}

public sealed class ShapeData {
    public string Kind = "Circle";
    public string Color = "Blue";
    public int X = 10;
    public int Y = 20;
    public ShapeData DeepCopy() => new() {
        Kind = Kind, Color = Color, X = X, Y = Y
    };
}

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

public static class Program {
    public static void Main() {
        var original = new Shape();
        var copy = original.Clone();
        copy.MoveTo(40, 50);
        copy.ChangeColor("Red");
        Console.WriteLine("Original: " + original.Describe());
        Console.WriteLine("Copy: " + copy.Describe());
    }
}
