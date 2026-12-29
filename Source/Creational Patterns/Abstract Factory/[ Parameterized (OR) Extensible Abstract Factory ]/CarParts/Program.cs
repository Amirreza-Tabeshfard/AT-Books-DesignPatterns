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

public enum CarFamily {
    Electric, Combustion
}

public sealed class CarFactoryRegistry {
    private readonly Dictionary<CarFamily, Func<ICarPartsFactory>>_registrations = new();
    public void Register(CarFamily family, Func<ICarPartsFactory> factory) => _registrations[family] = factory;
    public ICarPartsFactory Create(CarFamily family) => _registrations.TryGetValue(family, out var factory) ? factory() : throw new InvalidOperationException($"No factory registered for {family}.");
}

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

public static class Program {
    public static void Main() {
        var registry = new CarFactoryRegistry();
        registry.Register(CarFamily.Electric, () => new ElectricCarFactory());
        registry.Register(CarFamily.Combustion, () => new CombustionCarFactory());
        var client = new CarAssemblyLine();
        client.Render(registry.Create(CarFamily.Electric));
    }
}
