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

public sealed class ComputerBuilder {
    private readonly List<Action<Computer>>_steps = new();
    public ComputerBuilder WithCpu() {
        _steps.Add(item => item.Components.Add("8-core CPU"));
        return this;
    }
    public ComputerBuilder WithMemory() {
        _steps.Add(item => item.Components.Add("32 GB RAM"));
        return this;
    }
    public ComputerBuilder WithStorage() {
        _steps.Add(item => item.Components.Add("1 TB SSD"));
        return this;
    }
    public ComputerBuilder WithGraphics() {
        _steps.Add(item => item.Components.Add("Dedicated GPU"));
        return this;
    }
    public Computer Build() {
        var item = new Computer();
        foreach (Action<Computer> step in _steps) step(item);
        return item;
    }
}

public static class Program {
    public static void Main() {
        var item = new ComputerBuilder().WithCpu().WithMemory().WithStorage().WithGraphics().Build();
        Console.WriteLine(item.Describe());
    }
}
