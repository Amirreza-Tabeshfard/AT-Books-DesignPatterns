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
