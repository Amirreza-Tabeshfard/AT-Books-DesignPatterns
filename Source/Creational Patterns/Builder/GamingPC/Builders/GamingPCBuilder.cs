using ATBooks.DesignPatterns.Creational.Builder.Models;
namespace ATBooks.DesignPatterns.Creational.Builder.Builders;

public sealed class GamingPCBuilder : IGamingPCBuilder
{
    private string _cpu = "Not selected";
    private int _ramGb = 16;
    private string _gpu = "Integrated graphics";
    private string _storage = "512GB SSD";
    private int _powerSupplyWatts = 550;

    public IGamingPCBuilder WithCpu(string cpu)
    {
        _cpu = cpu;
        return this;
    }
    public IGamingPCBuilder WithRam(int ramGb)
    {
        _ramGb = ramGb;
        return this;
    }

    public IGamingPCBuilder WithGpu(string gpu)
    {
        _gpu = gpu;
        return this;
    }

    public IGamingPCBuilder WithStorage(string storage)
    {
        _storage = storage;
        return this;
    }

    public IGamingPCBuilder WithPowerSupply(int watts)
    {
        _powerSupplyWatts = watts;
        return this;
    }

    public GamingPC Build() => new()
    {
            Cpu = _cpu,
            RamGb = _ramGb,
            Gpu = _gpu,
            Storage = _storage,
            PowerSupplyWatts = _powerSupplyWatts
    };
}