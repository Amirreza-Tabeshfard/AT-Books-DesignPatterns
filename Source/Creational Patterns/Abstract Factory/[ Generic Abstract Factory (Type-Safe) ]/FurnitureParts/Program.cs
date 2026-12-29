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

public interface IFamilyFactory<TFirst, TSecond, TThird> where TFirst : IChair where TSecond : ISofa where TThird : ICoffeeTable {
    TFirst CreateChair();
    TSecond CreateSofa();
    TThird CreateCoffeeTable();
}

public sealed class ModernFurnitureFactory : IFamilyFactory<ModernChair, ModernSofa, ModernCoffeeTable> {
    public ModernChair CreateChair() => new();
    public ModernSofa CreateSofa() => new();
    public ModernCoffeeTable CreateCoffeeTable() => new();
}

public sealed class VictorianFurnitureFactory : IFamilyFactory<VictorianChair, VictorianSofa, VictorianCoffeeTable> {
    public VictorianChair CreateChair() => new();
    public VictorianSofa CreateSofa() => new();
    public VictorianCoffeeTable CreateCoffeeTable() => new();
}

public sealed class ArtDecoFurnitureFactory : IFamilyFactory<ArtDecoChair, ArtDecoSofa, ArtDecoCoffeeTable> {
    public ArtDecoChair CreateChair() => new();
    public ArtDecoSofa CreateSofa() => new();
    public ArtDecoCoffeeTable CreateCoffeeTable() => new();
}

public sealed class FurnitureRoom {
    public void Render<TFirst, TSecond, TThird>(IFamilyFactory<TFirst, TSecond, TThird> factory) where TFirst : IChair where TSecond : ISofa where TThird : ICoffeeTable {
        IChair chair = factory.CreateChair();
        Console.WriteLine(chair.SitOn());
        ISofa sofa = factory.CreateSofa();
        Console.WriteLine(sofa.RelaxOn());
        ICoffeeTable coffeeTable = factory.CreateCoffeeTable();
        Console.WriteLine(coffeeTable.PlaceCoffee());
    }
}

public static class Program {
    public static void Main() => new FurnitureRoom().Render(new ModernFurnitureFactory());
}
