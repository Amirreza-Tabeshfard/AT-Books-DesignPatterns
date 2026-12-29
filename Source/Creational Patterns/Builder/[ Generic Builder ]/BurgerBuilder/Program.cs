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

public sealed class GenericBuilder<TProduct> {
    private readonly Func<TProduct> _factory;
    private readonly List<Action<TProduct>>_steps = new();
    public GenericBuilder(Func<TProduct> factory) => _factory = factory;
    public GenericBuilder<TProduct> AddStep(Action<TProduct> step) {
        _steps.Add(step);
        return this;
    }
    public TProduct Build() {
        TProduct item = _factory();
        foreach (Action<TProduct> step in _steps) step(item);
        return item;
    }
}

public sealed class BurgerBuilder {
    private readonly GenericBuilder<Burger> _inner = new(() => new Burger());
    public BurgerBuilder WithBun() {
        _inner.AddStep(item => item.Components.Add("Sesame bun"));
        return this;
    }
    public BurgerBuilder WithPatty() {
        _inner.AddStep(item => item.Components.Add("Beef patty"));
        return this;
    }
    public BurgerBuilder WithToppings() {
        _inner.AddStep(item => item.Components.Add("Lettuce, tomato and sauce"));
        return this;
    }
    public Burger Build() => _inner.Build();
}

public static class Program {
    public static void Main() {
        var item = new BurgerBuilder().WithBun().WithPatty().WithToppings().Build();
        Console.WriteLine(item.Describe());
    }
}
