public sealed class ComputerBuilder {
    private readonly Computer _product = new();
    public ComputerBuilder WithCpu() {
        _product.Components.Add("8-core CPU");
        return this;
    }
    public ComputerBuilder WithMemory() {
        _product.Components.Add("32 GB RAM");
        return this;
    }
    public ComputerBuilder WithStorage() {
        _product.Components.Add("1 TB SSD");
        return this;
    }
    public ComputerBuilder WithGraphics() {
        _product.Components.Add("Dedicated GPU");
        return this;
    }
    public Computer Build() => _product.Copy();
}
