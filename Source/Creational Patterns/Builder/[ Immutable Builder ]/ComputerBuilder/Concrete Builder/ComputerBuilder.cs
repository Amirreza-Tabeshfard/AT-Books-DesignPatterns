public sealed class ComputerBuilder {
    private readonly string _cpu;
    private readonly string _memory;
    private readonly string _storage;
    private readonly string _graphics;
    public ComputerBuilder() : this(string.Empty, string.Empty, string.Empty, string.Empty) {
    }
    private ComputerBuilder(string cpu, string memory, string storage, string graphics) {
        _cpu = cpu;
        _memory = memory;
        _storage = storage;
        _graphics = graphics;
    }
    public ComputerBuilder WithCpu() => new ComputerBuilder("8-core CPU", _memory, _storage, _graphics);
    public ComputerBuilder WithMemory() => new ComputerBuilder(_cpu, "32 GB RAM", _storage, _graphics);
    public ComputerBuilder WithStorage() => new ComputerBuilder(_cpu, _memory, "1 TB SSD", _graphics);
    public ComputerBuilder WithGraphics() => new ComputerBuilder(_cpu, _memory, _storage, "Dedicated GPU");
    public Computer Build() => new(_cpu, _memory, _storage, _graphics);
}
