public interface IFamilyFactory<TFirst, TSecond, TThird> where TFirst : IEngine where TSecond : ITransmission where TThird : IBrakeSystem {
    TFirst CreateEngine();
    TSecond CreateTransmission();
    TThird CreateBrakeSystem();
}
