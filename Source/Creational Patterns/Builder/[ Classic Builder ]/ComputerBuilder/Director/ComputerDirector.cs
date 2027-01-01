public sealed class ComputerDirector {
    public Computer BuildStandard(IComputerBuilder builder) {
        builder.Reset();
        builder.WithCpu();
        builder.WithMemory();
        builder.WithStorage();
        builder.WithGraphics();
        return builder.GetResult();
    }
}
