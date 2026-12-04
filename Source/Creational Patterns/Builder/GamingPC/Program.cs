using ATBooks.DesignPatterns.Creational.Builder.Builders;

GamingPCResult();

static void GamingPCResult()
{
    var result = new GamingPCBuilder().WithCpu("Ryzen 7").WithRam(32).WithGpu("RTX 4070").WithStorage("2TB NVMe").WithPowerSupply(750).Build();
    Console.WriteLine(result);
}