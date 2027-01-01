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
