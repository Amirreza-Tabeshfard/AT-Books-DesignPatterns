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

public interface IHouseBuilder {
    void Reset();
    void WithFoundation();
    void WithWalls();
    void WithRoof();
    House GetResult();
}

public sealed class StandardHouseBuilder : IHouseBuilder {
    private House _product = new();
    public void Reset() => _product = new House();
    public void WithFoundation() => _product.Components.Add("Reinforced foundation");
    public void WithWalls() => _product.Components.Add("Brick walls");
    public void WithRoof() => _product.Components.Add("Tile roof");
    public House GetResult() {
        var result = _product.Copy();
        Reset();
        return result;
    }
}

public sealed class AlternativeHouseBuilder : IHouseBuilder {
    private House _product = new();
    public void Reset() => _product = new House();
    public void WithFoundation() => _product.Components.Add("Stone foundation");
    public void WithWalls() => _product.Components.Add("Stone walls");
    public void WithRoof() => _product.Components.Add("Slate roof");
    public House GetResult() {
        var result = _product.Copy();
        Reset();
        return result;
    }
}

public sealed class HouseDirector {
    public House BuildStandard(IHouseBuilder builder) {
        builder.Reset();
        builder.WithFoundation();
        builder.WithWalls();
        builder.WithRoof();
        return builder.GetResult();
    }
}

public static class Program {
    public static void Main() {
        var director = new HouseDirector();
        var first = director.BuildStandard(new StandardHouseBuilder());
        var second = director.BuildStandard(new AlternativeHouseBuilder());
        Console.WriteLine("Standard: " + first.Describe());
        Console.WriteLine("Alternative: " + second.Describe());
    }
}
