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
