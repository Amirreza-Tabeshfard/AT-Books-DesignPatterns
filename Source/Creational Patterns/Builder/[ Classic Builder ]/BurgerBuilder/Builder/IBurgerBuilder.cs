public interface IBurgerBuilder {
    void Reset();
    void WithBun();
    void WithPatty();
    void WithToppings();
    Burger GetResult();
}
