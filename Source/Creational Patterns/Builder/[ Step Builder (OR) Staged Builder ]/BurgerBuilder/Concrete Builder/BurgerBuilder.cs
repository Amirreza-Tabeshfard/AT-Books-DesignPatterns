public sealed class BurgerBuilder : IBurgerFirstStage, IBurgerSecondStage, IBurgerThirdStage, IBurgerReadyStage {
    private readonly Burger _product = new();
    public static IBurgerFirstStage Start() => new BurgerBuilder();
    public IBurgerSecondStage WithBun() {
        _product.Components.Add("Sesame bun");
        return this;
    }
    public IBurgerThirdStage WithPatty() {
        _product.Components.Add("Beef patty");
        return this;
    }
    public IBurgerReadyStage WithToppings() {
        _product.Components.Add("Lettuce, tomato and sauce");
        return this;
    }
    public Burger Build() => _product.Copy();
}
