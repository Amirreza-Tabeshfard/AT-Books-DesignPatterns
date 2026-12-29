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

public abstract class Builder<TSelf> where TSelf : Builder<TSelf> {
    protected readonly Burger Product = new();
    protected TSelf Add(string component) {
        Product.Components.Add(component);
        return (TSelf) this;
    }
    public Burger Build() => Product.Copy();
}

public sealed class BurgerBuilder : Builder<BurgerBuilder> {
    public BurgerBuilder WithBun() => Add("Sesame bun");
    public BurgerBuilder WithPatty() => Add("Beef patty");
    public BurgerBuilder WithToppings() => Add("Lettuce, tomato and sauce");
}

public static class Program {
    public static void Main() {
        var item = new BurgerBuilder().WithBun().WithPatty().WithToppings().Build();
        Console.WriteLine(item.Describe());
    }
}
