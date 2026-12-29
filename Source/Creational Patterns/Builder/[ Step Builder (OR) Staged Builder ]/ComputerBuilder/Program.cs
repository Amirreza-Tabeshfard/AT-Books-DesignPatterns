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

public interface IComputerFirstStage {
    IComputerSecondStage WithCpu();
}

public interface IComputerSecondStage {
    IComputerThirdStage WithMemory();
}

public interface IComputerThirdStage {
    IComputerFourthStage WithStorage();
}

public interface IComputerFourthStage {
    IComputerReadyStage WithGraphics();
}

public interface IComputerReadyStage {
    Computer Build();
}

public sealed class ComputerBuilder : IComputerFirstStage, IComputerSecondStage, IComputerThirdStage, IComputerReadyStage, IComputerFourthStage {
    private readonly Computer _product = new();
    public static IComputerFirstStage Start() => new ComputerBuilder();
    public IComputerSecondStage WithCpu() {
        _product.Components.Add("8-core CPU");
        return this;
    }
    public IComputerThirdStage WithMemory() {
        _product.Components.Add("32 GB RAM");
        return this;
    }
    public IComputerFourthStage WithStorage() {
        _product.Components.Add("1 TB SSD");
        return this;
    }
    public IComputerReadyStage WithGraphics() {
        _product.Components.Add("Dedicated GPU");
        return this;
    }
    public Computer Build() => _product.Copy();
}

public static class Program {
    public static void Main() {
        Computer item = ComputerBuilder.Start().WithCpu().WithMemory().WithStorage().WithGraphics().Build();
        Console.WriteLine(item.Describe());
    }
}
