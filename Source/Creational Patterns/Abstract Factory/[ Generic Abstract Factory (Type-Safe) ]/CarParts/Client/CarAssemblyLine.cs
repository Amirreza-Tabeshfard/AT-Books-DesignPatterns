public sealed class CarAssemblyLine {
    public void Render<TFirst, TSecond, TThird>(IFamilyFactory<TFirst, TSecond, TThird> factory) where TFirst : IEngine where TSecond : ITransmission where TThird : IBrakeSystem {
        IEngine engine = factory.CreateEngine();
        Console.WriteLine(engine.Start());
        ITransmission transmission = factory.CreateTransmission();
        Console.WriteLine(transmission.Shift());
        IBrakeSystem brakeSystem = factory.CreateBrakeSystem();
        Console.WriteLine(brakeSystem.Stop());
    }
}
