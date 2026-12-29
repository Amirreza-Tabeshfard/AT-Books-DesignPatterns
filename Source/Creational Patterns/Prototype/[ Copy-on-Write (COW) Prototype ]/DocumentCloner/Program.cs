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

public sealed class DocumentData {
    public string Title = "Creational Patterns";
    public List<string> Tags = new() {
        "C#", "UML"
    };
    public DocumentData DeepCopy() {
        var copy = new DocumentData {
            Title = Title, Tags = new List<string>(Tags)
        };
        return copy;
    }
}

public sealed class Document {
    private readonly CopyOnWriteBox<DocumentData> _data;
    public Document() : this(new CopyOnWriteBox<DocumentData>(new DocumentData())) {
    }
    private Document(CopyOnWriteBox<DocumentData> data) => _data = data;
    public Document Clone() => new(_data.Share());
    public string Title => _data.Read().Title;
    public void AddTag(string tag) => _data.Mutate(x => x.DeepCopy(), x => x.Tags.Add(tag));
    public string Describe() => _data.Read().Title + ": " + string.Join(", ", _data.Read().Tags);
}

public static class Program {
    public static void Main() {
        var original = new Document();
        var copy = original.Clone();
        copy.AddTag("Prototype");
        Console.WriteLine("Original: " + original.Describe());
        Console.WriteLine("Copy: " + copy.Describe());
    }
}
