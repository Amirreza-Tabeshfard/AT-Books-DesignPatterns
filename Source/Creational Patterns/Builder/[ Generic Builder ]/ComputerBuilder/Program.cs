public sealed class Computer {
    public List<string> Components {
        get;
    } = new();
    public string Describe() => string.Join(" | ", Components);
    public Computer Copy() {
        var copy = new Computer();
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

public sealed class ComputerBuilder {
    private readonly GenericBuilder<Computer> _inner = new(() => new Computer());
    public ComputerBuilder WithCpu() {
        _inner.AddStep(item => item.Components.Add("8-core CPU"));
        return this;
    }
    public ComputerBuilder WithMemory() {
        _inner.AddStep(item => item.Components.Add("32 GB RAM"));
        return this;
    }
    public ComputerBuilder WithStorage() {
        _inner.AddStep(item => item.Components.Add("1 TB SSD"));
        return this;
    }
    public ComputerBuilder WithGraphics() {
        _inner.AddStep(item => item.Components.Add("Dedicated GPU"));
        return this;
    }
    public Computer Build() => _inner.Build();
}

public static class Program {
    public static void Main() {
        var item = new ComputerBuilder().WithCpu().WithMemory().WithStorage().WithGraphics().Build();
        Console.WriteLine(item.Describe());
    }
}
