public sealed class BurgerBuilder {
    private readonly string _bun;
    private readonly string _patty;
    private readonly string _toppings;
    public BurgerBuilder() : this(string.Empty, string.Empty, string.Empty) {
    }
    private BurgerBuilder(string bun, string patty, string toppings) {
        _bun = bun;
        _patty = patty;
        _toppings = toppings;
    }
    public BurgerBuilder WithBun() => new BurgerBuilder("Sesame bun", _patty, _toppings);
    public BurgerBuilder WithPatty() => new BurgerBuilder(_bun, "Beef patty", _toppings);
    public BurgerBuilder WithToppings() => new BurgerBuilder(_bun, _patty, "Lettuce, tomato and sauce");
    public Burger Build() => new(_bun, _patty, _toppings);
}
