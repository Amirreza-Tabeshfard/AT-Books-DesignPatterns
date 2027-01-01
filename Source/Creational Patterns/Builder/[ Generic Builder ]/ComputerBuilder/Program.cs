public static class Program {
    public static void Main() {
        var item = new ComputerBuilder().WithCpu().WithMemory().WithStorage().WithGraphics().Build();
        Console.WriteLine(item.Describe());
    }
}
