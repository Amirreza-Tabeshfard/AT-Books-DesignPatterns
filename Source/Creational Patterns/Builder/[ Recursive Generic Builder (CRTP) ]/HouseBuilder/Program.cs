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

public abstract class Builder<TSelf> where TSelf : Builder<TSelf> {
    protected readonly House Product = new();
    protected TSelf Add(string component) {
        Product.Components.Add(component);
        return (TSelf) this;
    }
    public House Build() => Product.Copy();
}

public sealed class HouseBuilder : Builder<HouseBuilder> {
    public HouseBuilder WithFoundation() => Add("Reinforced foundation");
    public HouseBuilder WithWalls() => Add("Brick walls");
    public HouseBuilder WithRoof() => Add("Tile roof");
}

public static class Program {
    public static void Main() {
        var item = new HouseBuilder().WithFoundation().WithWalls().WithRoof().Build();
        Console.WriteLine(item.Describe());
    }
}
