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
