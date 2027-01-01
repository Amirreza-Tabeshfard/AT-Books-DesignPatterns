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
