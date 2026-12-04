using ATBooks.DesignPatterns.Creational.Builder.Models;
namespace ATBooks.DesignPatterns.Creational.Builder.Builders;

public interface IGamingPCBuilder
{
    IGamingPCBuilder WithCpu(string cpu);
    IGamingPCBuilder WithRam(int ramGb);
    IGamingPCBuilder WithGpu(string gpu);
    IGamingPCBuilder WithStorage(string storage);
    IGamingPCBuilder WithPowerSupply(int watts);
    GamingPC Build();
}