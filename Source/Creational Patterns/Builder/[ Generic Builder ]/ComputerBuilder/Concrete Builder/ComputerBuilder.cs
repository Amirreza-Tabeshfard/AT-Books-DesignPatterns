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
