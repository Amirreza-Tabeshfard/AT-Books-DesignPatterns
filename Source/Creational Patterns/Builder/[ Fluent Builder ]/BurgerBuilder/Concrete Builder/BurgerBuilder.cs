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
