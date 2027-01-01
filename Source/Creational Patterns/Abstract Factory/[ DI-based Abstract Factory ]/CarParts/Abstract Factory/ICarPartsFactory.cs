public interface ICarPartsFactory {
    IEngine CreateEngine();
    ITransmission CreateTransmission();
    IBrakeSystem CreateBrakeSystem();
}
