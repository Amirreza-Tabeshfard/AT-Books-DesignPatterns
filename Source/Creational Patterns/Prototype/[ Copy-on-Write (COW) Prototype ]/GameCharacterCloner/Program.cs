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

public sealed class CharacterData {
    public string Name = "Knight";
    public int Health = 100;
    public List<string> Inventory = new() {
        "Sword", "Shield"
    };
    public CharacterData DeepCopy() => new() {
        Name = Name, Health = Health, Inventory = new List<string>(Inventory)
    };
}

public sealed class GameCharacter {
    private readonly CopyOnWriteBox<CharacterData> _data;
    public GameCharacter() : this(new CopyOnWriteBox<CharacterData>(new CharacterData())) {
    }
    private GameCharacter(CopyOnWriteBox<CharacterData> data) => _data = data;
    public GameCharacter Clone() => new(_data.Share());
    public void AddItem(string item) => _data.Mutate(x => x.DeepCopy(), x => x.Inventory.Add(item));
    public string Describe() => _data.Read().Name + " (HP " + _data.Read().Health + "): " + string.Join(", ", _data.Read().Inventory);
}

public static class Program {
    public static void Main() {
        var original = new GameCharacter();
        var copy = original.Clone();
        copy.AddItem("Potion");
        Console.WriteLine("Original: " + original.Describe());
        Console.WriteLine("Copy: " + copy.Describe());
    }
}
