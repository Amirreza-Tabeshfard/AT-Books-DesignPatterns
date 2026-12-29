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

public sealed class FurnitureRoom {
    private readonly IFurnitureFactory _factory;
    public FurnitureRoom(IFurnitureFactory factory) => _factory = factory;
    public void Render() {
        IChair chair = _factory.CreateChair();
        Console.WriteLine(chair.SitOn());
        ISofa sofa = _factory.CreateSofa();
        Console.WriteLine(sofa.RelaxOn());
        ICoffeeTable coffeeTable = _factory.CreateCoffeeTable();
        Console.WriteLine(coffeeTable.PlaceCoffee());
    }
}

public static class CompositionRoot {
    public static FurnitureRoom CreateWindow() {
        IFurnitureFactory factory = new ModernFurnitureFactory();
        return new FurnitureRoom(factory);
    }
}

public static class Program {
    public static void Main() => CompositionRoot.CreateWindow().Render();
}
