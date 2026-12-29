public sealed class House {
    public List<string> Components {
        get;
    } = new();
    public string Describe() => string.Join(" | ", Components);
    public House Copy() {
        var copy = new House();
        copy.Components.AddRange(Components);
        return copy;
    }
}

public interface IHouseFirstStage {
    IHouseSecondStage WithFoundation();
}

public interface IHouseSecondStage {
    IHouseThirdStage WithWalls();
}

public interface IHouseThirdStage {
    IHouseReadyStage WithRoof();
}

public interface IHouseReadyStage {
    House Build();
}

public sealed class HouseBuilder : IHouseFirstStage, IHouseSecondStage, IHouseThirdStage, IHouseReadyStage {
    private readonly House _product = new();
    public static IHouseFirstStage Start() => new HouseBuilder();
    public IHouseSecondStage WithFoundation() {
        _product.Components.Add("Reinforced foundation");
        return this;
    }
    public IHouseThirdStage WithWalls() {
        _product.Components.Add("Brick walls");
        return this;
    }
    public IHouseReadyStage WithRoof() {
        _product.Components.Add("Tile roof");
        return this;
    }
    public House Build() => _product.Copy();
}

public static class Program {
    public static void Main() {
        House item = HouseBuilder.Start().WithFoundation().WithWalls().WithRoof().Build();
        Console.WriteLine(item.Describe());
    }
}
