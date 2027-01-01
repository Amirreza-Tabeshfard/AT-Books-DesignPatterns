public sealed class CombustionCarFactory : IFamilyFactory<CombustionEngine, CombustionTransmission, CombustionBrakeSystem> {
    public CombustionEngine CreateEngine() => new();
    public CombustionTransmission CreateTransmission() => new();
    public CombustionBrakeSystem CreateBrakeSystem() => new();
}
