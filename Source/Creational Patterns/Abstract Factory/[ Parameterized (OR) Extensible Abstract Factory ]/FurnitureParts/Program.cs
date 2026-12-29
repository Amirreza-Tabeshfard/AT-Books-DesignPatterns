public interface IChair {
    string SitOn();
}

public interface ISofa {
    string RelaxOn();
}

public interface ICoffeeTable {
    string PlaceCoffee();
}

public sealed class ModernChair : IChair {
    public string SitOn() => "Sit on a Modern chair.";
}

public sealed class ModernSofa : ISofa {
    public string RelaxOn() => "Relax on a Modern sofa.";
}

public sealed class ModernCoffeeTable : ICoffeeTable {
    public string PlaceCoffee() => "Place coffee on a Modern coffee table.";
}

public sealed class VictorianChair : IChair {
    public string SitOn() => "Sit on a Victorian chair.";
}

public sealed class VictorianSofa : ISofa {
    public string RelaxOn() => "Relax on a Victorian sofa.";
}

public sealed class VictorianCoffeeTable : ICoffeeTable {
    public string PlaceCoffee() => "Place coffee on a Victorian coffee table.";
}

public sealed class ArtDecoChair : IChair {
    public string SitOn() => "Sit on a ArtDeco chair.";
}

public sealed class ArtDecoSofa : ISofa {
    public string RelaxOn() => "Relax on a ArtDeco sofa.";
}

public sealed class ArtDecoCoffeeTable : ICoffeeTable {
    public string PlaceCoffee() => "Place coffee on a ArtDeco coffee table.";
}

public interface IFurnitureFactory {
    IChair CreateChair();
    ISofa CreateSofa();
    ICoffeeTable CreateCoffeeTable();
}

public sealed class ModernFurnitureFactory : IFurnitureFactory {
    public IChair CreateChair() => new ModernChair();
    public ISofa CreateSofa() => new ModernSofa();
    public ICoffeeTable CreateCoffeeTable() => new ModernCoffeeTable();
}

public sealed class VictorianFurnitureFactory : IFurnitureFactory {
    public IChair CreateChair() => new VictorianChair();
    public ISofa CreateSofa() => new VictorianSofa();
    public ICoffeeTable CreateCoffeeTable() => new VictorianCoffeeTable();
}

public sealed class ArtDecoFurnitureFactory : IFurnitureFactory {
    public IChair CreateChair() => new ArtDecoChair();
    public ISofa CreateSofa() => new ArtDecoSofa();
    public ICoffeeTable CreateCoffeeTable() => new ArtDecoCoffeeTable();
}

public enum FurnitureFamily {
    Modern, Victorian, ArtDeco
}

public sealed class FurnitureFactoryRegistry {
    private readonly Dictionary<FurnitureFamily, Func<IFurnitureFactory>>_registrations = new();
    public void Register(FurnitureFamily family, Func<IFurnitureFactory> factory) => _registrations[family] = factory;
    public IFurnitureFactory Create(FurnitureFamily family) => _registrations.TryGetValue(family, out var factory) ? factory() : throw new InvalidOperationException($"No factory registered for {family}.");
}

public sealed class FurnitureRoom {
    public void Render(IFurnitureFactory factory) {
        IChair chair = factory.CreateChair();
        Console.WriteLine(chair.SitOn());
        ISofa sofa = factory.CreateSofa();
        Console.WriteLine(sofa.RelaxOn());
        ICoffeeTable coffeeTable = factory.CreateCoffeeTable();
        Console.WriteLine(coffeeTable.PlaceCoffee());
    }
}

public static class Program {
    public static void Main() {
        var registry = new FurnitureFactoryRegistry();
        registry.Register(FurnitureFamily.Modern, () => new ModernFurnitureFactory());
        registry.Register(FurnitureFamily.Victorian, () => new VictorianFurnitureFactory());
        registry.Register(FurnitureFamily.ArtDeco, () => new ArtDecoFurnitureFactory());
        var client = new FurnitureRoom();
        client.Render(registry.Create(FurnitureFamily.Modern));
    }
}
