public static class Program {
    public static void Main() {
        Computer item = ComputerBuilder.Start().WithCpu().WithMemory().WithStorage().WithGraphics().Build();
        Console.WriteLine(item.Describe());
    }
}
