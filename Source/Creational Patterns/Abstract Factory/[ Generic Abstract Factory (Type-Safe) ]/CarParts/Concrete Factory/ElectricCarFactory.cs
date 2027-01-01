public sealed class ElectricCarFactory : IFamilyFactory<ElectricEngine, ElectricTransmission, ElectricBrakeSystem> {
    public ElectricEngine CreateEngine() => new();
    public ElectricTransmission CreateTransmission() => new();
    public ElectricBrakeSystem CreateBrakeSystem() => new();
}
