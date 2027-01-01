public sealed class CombustionCarFactory : ICarPartsFactory {
    public IEngine CreateEngine() => new CombustionEngine();
    public ITransmission CreateTransmission() => new CombustionTransmission();
    public IBrakeSystem CreateBrakeSystem() => new CombustionBrakeSystem();
}
