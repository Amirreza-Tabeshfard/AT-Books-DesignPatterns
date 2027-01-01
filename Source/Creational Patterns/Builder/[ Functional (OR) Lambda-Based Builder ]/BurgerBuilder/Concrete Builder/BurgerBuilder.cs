public sealed class BurgerBuilder {
    private readonly List<Action<Burger>>_steps = new();
    public BurgerBuilder WithBun() {
        _steps.Add(item => item.Components.Add("Sesame bun"));
        return this;
    }
    public BurgerBuilder WithPatty() {
        _steps.Add(item => item.Components.Add("Beef patty"));
        return this;
    }
    public BurgerBuilder WithToppings() {
        _steps.Add(item => item.Components.Add("Lettuce, tomato and sauce"));
        return this;
    }
    public Burger Build() {
        var item = new Burger();
        foreach (Action<Burger> step in _steps) step(item);
        return item;
    }
}
