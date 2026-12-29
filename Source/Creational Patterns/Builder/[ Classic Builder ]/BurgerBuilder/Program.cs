public sealed class Burger {
    public List<string> Components {
        get;
    } = new();
    public string Describe() => string.Join(" | ", Components);
    public Burger Copy() {
        var copy = new Burger();
        copy.Components.AddRange(Components);
        return copy;
    }
}

public interface IBurgerBuilder {
    void Reset();
    void WithBun();
    void WithPatty();
    void WithToppings();
    Burger GetResult();
}

public sealed class StandardBurgerBuilder : IBurgerBuilder {
    private Burger _product = new();
    public void Reset() => _product = new Burger();
    public void WithBun() => _product.Components.Add("Sesame bun");
    public void WithPatty() => _product.Components.Add("Beef patty");
    public void WithToppings() => _product.Components.Add("Lettuce, tomato and sauce");
    public Burger GetResult() {
        var result = _product.Copy();
        Reset();
        return result;
    }
}

public sealed class AlternativeBurgerBuilder : IBurgerBuilder {
    private Burger _product = new();
    public void Reset() => _product = new Burger();
    public void WithBun() => _product.Components.Add("Whole-grain bun");
    public void WithPatty() => _product.Components.Add("Plant-based patty");
    public void WithToppings() => _product.Components.Add("Avocado and vegan sauce");
    public Burger GetResult() {
        var result = _product.Copy();
        Reset();
        return result;
    }
}

public sealed class BurgerDirector {
    public Burger BuildStandard(IBurgerBuilder builder) {
        builder.Reset();
        builder.WithBun();
        builder.WithPatty();
        builder.WithToppings();
        return builder.GetResult();
    }
}

public static class Program {
    public static void Main() {
        var director = new BurgerDirector();
        var first = director.BuildStandard(new StandardBurgerBuilder());
        var second = director.BuildStandard(new AlternativeBurgerBuilder());
        Console.WriteLine("Standard: " + first.Describe());
        Console.WriteLine("Alternative: " + second.Describe());
    }
}
