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

public sealed class BurgerBuilder {
    private readonly Burger _product = new();
    public BurgerBuilder WithBun() {
        _product.Components.Add("Sesame bun");
        return this;
    }
    public BurgerBuilder WithPatty() {
        _product.Components.Add("Beef patty");
        return this;
    }
    public BurgerBuilder WithToppings() {
        _product.Components.Add("Lettuce, tomato and sauce");
        return this;
    }
    public Burger Build() => _product.Copy();
}

public static class Program {
    public static void Main() {
        Burger item = new BurgerBuilder().WithBun().WithPatty().WithToppings().Build();
        Console.WriteLine(item.Describe());
    }
}
