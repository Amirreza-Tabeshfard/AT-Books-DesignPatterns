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
