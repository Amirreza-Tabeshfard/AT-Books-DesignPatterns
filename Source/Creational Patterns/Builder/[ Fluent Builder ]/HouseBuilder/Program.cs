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

public sealed class HouseBuilder {
    private readonly House _product = new();
    public HouseBuilder WithFoundation() {
        _product.Components.Add("Reinforced foundation");
        return this;
    }
    public HouseBuilder WithWalls() {
        _product.Components.Add("Brick walls");
        return this;
    }
    public HouseBuilder WithRoof() {
        _product.Components.Add("Tile roof");
        return this;
    }
    public House Build() => _product.Copy();
}

public static class Program {
    public static void Main() {
        House item = new HouseBuilder().WithFoundation().WithWalls().WithRoof().Build();
        Console.WriteLine(item.Describe());
    }
}
