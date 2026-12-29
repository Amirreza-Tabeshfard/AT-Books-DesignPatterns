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

public sealed class GenericBuilder<TProduct> {
    private readonly Func<TProduct> _factory;
    private readonly List<Action<TProduct>>_steps = new();
    public GenericBuilder(Func<TProduct> factory) => _factory = factory;
    public GenericBuilder<TProduct> AddStep(Action<TProduct> step) {
        _steps.Add(step);
        return this;
    }
    public TProduct Build() {
        TProduct item = _factory();
        foreach (Action<TProduct> step in _steps) step(item);
        return item;
    }
}

public sealed class HouseBuilder {
    private readonly GenericBuilder<House> _inner = new(() => new House());
    public HouseBuilder WithFoundation() {
        _inner.AddStep(item => item.Components.Add("Reinforced foundation"));
        return this;
    }
    public HouseBuilder WithWalls() {
        _inner.AddStep(item => item.Components.Add("Brick walls"));
        return this;
    }
    public HouseBuilder WithRoof() {
        _inner.AddStep(item => item.Components.Add("Tile roof"));
        return this;
    }
    public House Build() => _inner.Build();
}

public static class Program {
    public static void Main() {
        var item = new HouseBuilder().WithFoundation().WithWalls().WithRoof().Build();
        Console.WriteLine(item.Describe());
    }
}
