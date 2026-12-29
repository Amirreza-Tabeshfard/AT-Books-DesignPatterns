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

public interface IFamilyFactory<TFirst, TSecond, TThird> where TFirst : IEngine where TSecond : ITransmission where TThird : IBrakeSystem {
    TFirst CreateEngine();
    TSecond CreateTransmission();
    TThird CreateBrakeSystem();
}

public sealed class ElectricCarFactory : IFamilyFactory<ElectricEngine, ElectricTransmission, ElectricBrakeSystem> {
    public ElectricEngine CreateEngine() => new();
    public ElectricTransmission CreateTransmission() => new();
    public ElectricBrakeSystem CreateBrakeSystem() => new();
}

public sealed class CombustionCarFactory : IFamilyFactory<CombustionEngine, CombustionTransmission, CombustionBrakeSystem> {
    public CombustionEngine CreateEngine() => new();
    public CombustionTransmission CreateTransmission() => new();
    public CombustionBrakeSystem CreateBrakeSystem() => new();
}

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

public static class Program {
    public static void Main() => new CarAssemblyLine().Render(new ElectricCarFactory());
}
