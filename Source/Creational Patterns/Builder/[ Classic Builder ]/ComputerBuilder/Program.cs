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

public interface IComputerBuilder {
    void Reset();
    void WithCpu();
    void WithMemory();
    void WithStorage();
    void WithGraphics();
    Computer GetResult();
}

public sealed class StandardComputerBuilder : IComputerBuilder {
    private Computer _product = new();
    public void Reset() => _product = new Computer();
    public void WithCpu() => _product.Components.Add("8-core CPU");
    public void WithMemory() => _product.Components.Add("32 GB RAM");
    public void WithStorage() => _product.Components.Add("1 TB SSD");
    public void WithGraphics() => _product.Components.Add("Dedicated GPU");
    public Computer GetResult() {
        var result = _product.Copy();
        Reset();
        return result;
    }
}

public sealed class AlternativeComputerBuilder : IComputerBuilder {
    private Computer _product = new();
    public void Reset() => _product = new Computer();
    public void WithCpu() => _product.Components.Add("Energy-efficient CPU");
    public void WithMemory() => _product.Components.Add("16 GB RAM");
    public void WithStorage() => _product.Components.Add("512 GB SSD");
    public void WithGraphics() => _product.Components.Add("Integrated graphics");
    public Computer GetResult() {
        var result = _product.Copy();
        Reset();
        return result;
    }
}

public sealed class ComputerDirector {
    public Computer BuildStandard(IComputerBuilder builder) {
        builder.Reset();
        builder.WithCpu();
        builder.WithMemory();
        builder.WithStorage();
        builder.WithGraphics();
        return builder.GetResult();
    }
}

public static class Program {
    public static void Main() {
        var director = new ComputerDirector();
        var first = director.BuildStandard(new StandardComputerBuilder());
        var second = director.BuildStandard(new AlternativeComputerBuilder());
        Console.WriteLine("Standard: " + first.Describe());
        Console.WriteLine("Alternative: " + second.Describe());
    }
}
