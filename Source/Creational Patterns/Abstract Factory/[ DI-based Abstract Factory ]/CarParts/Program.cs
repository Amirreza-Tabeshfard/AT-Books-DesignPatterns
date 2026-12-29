public interface IEngine {
    string Start();
}

public interface ITransmission {
    string Shift();
}

public interface IBrakeSystem {
    string Stop();
}

public sealed class ElectricEngine : IEngine {
    public string Start() => "Electric engine started.";
}

public sealed class ElectricTransmission : ITransmission {
    public string Shift() => "Electric transmission shifted.";
}

public sealed class ElectricBrakeSystem : IBrakeSystem {
    public string Stop() => "Electric brake system engaged.";
}

public sealed class CombustionEngine : IEngine {
    public string Start() => "Combustion engine started.";
}

public sealed class CombustionTransmission : ITransmission {
    public string Shift() => "Combustion transmission shifted.";
}

public sealed class CombustionBrakeSystem : IBrakeSystem {
    public string Stop() => "Combustion brake system engaged.";
}

public interface ICarPartsFactory {
    IEngine CreateEngine();
    ITransmission CreateTransmission();
    IBrakeSystem CreateBrakeSystem();
}

public sealed class ElectricCarFactory : ICarPartsFactory {
    public IEngine CreateEngine() => new ElectricEngine();
    public ITransmission CreateTransmission() => new ElectricTransmission();
    public IBrakeSystem CreateBrakeSystem() => new ElectricBrakeSystem();
}

public sealed class CombustionCarFactory : ICarPartsFactory {
    public IEngine CreateEngine() => new CombustionEngine();
    public ITransmission CreateTransmission() => new CombustionTransmission();
    public IBrakeSystem CreateBrakeSystem() => new CombustionBrakeSystem();
}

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

public static class CompositionRoot {
    public static CarAssemblyLine CreateWindow() {
        ICarPartsFactory factory = new ElectricCarFactory();
        return new CarAssemblyLine(factory);
    }
}

public static class Program {
    public static void Main() => CompositionRoot.CreateWindow().Render();
}
