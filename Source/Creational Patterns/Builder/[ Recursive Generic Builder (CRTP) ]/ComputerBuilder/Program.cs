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

public abstract class Builder<TSelf> where TSelf : Builder<TSelf> {
    protected readonly Computer Product = new();
    protected TSelf Add(string component) {
        Product.Components.Add(component);
        return (TSelf) this;
    }
    public Computer Build() => Product.Copy();
}

public sealed class ComputerBuilder : Builder<ComputerBuilder> {
    public ComputerBuilder WithCpu() => Add("8-core CPU");
    public ComputerBuilder WithMemory() => Add("32 GB RAM");
    public ComputerBuilder WithStorage() => Add("1 TB SSD");
    public ComputerBuilder WithGraphics() => Add("Dedicated GPU");
}

public static class Program {
    public static void Main() {
        var item = new ComputerBuilder().WithCpu().WithMemory().WithStorage().WithGraphics().Build();
        Console.WriteLine(item.Describe());
    }
}
