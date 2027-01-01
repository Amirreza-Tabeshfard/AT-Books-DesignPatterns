public sealed class BurgerDirector {
    public Burger BuildStandard(IBurgerBuilder builder) {
        builder.Reset();
        builder.WithBun();
        builder.WithPatty();
        builder.WithToppings();
        return builder.GetResult();
    }
}
