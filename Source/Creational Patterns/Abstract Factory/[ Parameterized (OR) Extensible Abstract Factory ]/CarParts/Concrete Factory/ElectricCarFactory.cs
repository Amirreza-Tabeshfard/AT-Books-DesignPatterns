public sealed class ElectricCarFactory : ICarPartsFactory {
    public IEngine CreateEngine() => new ElectricEngine();
    public ITransmission CreateTransmission() => new ElectricTransmission();
    public IBrakeSystem CreateBrakeSystem() => new ElectricBrakeSystem();
}
