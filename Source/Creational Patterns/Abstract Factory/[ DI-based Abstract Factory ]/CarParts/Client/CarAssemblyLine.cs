public sealed class CarAssemblyLine {
    private readonly ICarPartsFactory _factory;
    public CarAssemblyLine(ICarPartsFactory factory) => _factory = factory;
    public void Render() {
        IEngine engine = _factory.CreateEngine();
        Console.WriteLine(engine.Start());
        ITransmission transmission = _factory.CreateTransmission();
        Console.WriteLine(transmission.Shift());
        IBrakeSystem brakeSystem = _factory.CreateBrakeSystem();
        Console.WriteLine(brakeSystem.Stop());
    }
}
