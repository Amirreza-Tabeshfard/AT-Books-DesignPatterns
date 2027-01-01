public sealed class BurgerBuilder : Builder<BurgerBuilder> {
    public BurgerBuilder WithBun() => Add("Sesame bun");
    public BurgerBuilder WithPatty() => Add("Beef patty");
    public BurgerBuilder WithToppings() => Add("Lettuce, tomato and sauce");
}
