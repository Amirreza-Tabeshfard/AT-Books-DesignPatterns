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
