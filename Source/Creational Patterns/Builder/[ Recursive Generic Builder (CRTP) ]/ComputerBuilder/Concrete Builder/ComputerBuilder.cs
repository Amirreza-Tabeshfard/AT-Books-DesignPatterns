public sealed class ComputerBuilder : Builder<ComputerBuilder> {
    public ComputerBuilder WithCpu() => Add("8-core CPU");
    public ComputerBuilder WithMemory() => Add("32 GB RAM");
    public ComputerBuilder WithStorage() => Add("1 TB SSD");
    public ComputerBuilder WithGraphics() => Add("Dedicated GPU");
}
