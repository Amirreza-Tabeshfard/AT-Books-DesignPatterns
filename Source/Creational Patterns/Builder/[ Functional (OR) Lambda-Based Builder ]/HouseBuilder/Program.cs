public sealed class House {
    public List<string> Components {
        get;
    } = new();
    public string Describe() => string.Join(" | ", Components);
    public House Copy() {
        var copy = new House();
        copy.Components.AddRange(Components);
        return copy;
    }
}

public sealed class HouseBuilder {
    private readonly List<Action<House>>_steps = new();
    public HouseBuilder WithFoundation() {
        _steps.Add(item => item.Components.Add("Reinforced foundation"));
        return this;
    }
    public HouseBuilder WithWalls() {
        _steps.Add(item => item.Components.Add("Brick walls"));
        return this;
    }
    public HouseBuilder WithRoof() {
        _steps.Add(item => item.Components.Add("Tile roof"));
        return this;
    }
    public House Build() {
        var item = new House();
        foreach (Action<House> step in _steps) step(item);
        return item;
    }
}

public static class Program {
    public static void Main() {
        var item = new HouseBuilder().WithFoundation().WithWalls().WithRoof().Build();
        Console.WriteLine(item.Describe());
    }
}
