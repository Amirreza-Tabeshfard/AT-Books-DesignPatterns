public sealed class CarAssemblyLine {
    public void Render(ICarPartsFactory factory) {
        IEngine engine = factory.CreateEngine();
        Console.WriteLine(engine.Start());
        ITransmission transmission = factory.CreateTransmission();
        Console.WriteLine(transmission.Shift());
        IBrakeSystem brakeSystem = factory.CreateBrakeSystem();
        Console.WriteLine(brakeSystem.Stop());
    }
}
