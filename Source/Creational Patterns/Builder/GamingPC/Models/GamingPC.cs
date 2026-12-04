namespace ATBooks.DesignPatterns.Creational.Builder.Models;

public sealed class GamingPC
{
    public string Cpu { get; init; } = "Not selected";
    public int RamGb { get; init; } = 16;
    public string Gpu { get; init; } = "Integrated graphics";
    public string Storage { get; init; } = "512GB SSD";
    public int PowerSupplyWatts { get; init; } = 550;

    public override string ToString()
    {
        return $"PC: CPU={Cpu}, RAM={RamGb}GB, GPU={Gpu}, Storage={Storage}, PSU={PowerSupplyWatts}W";
    }
}