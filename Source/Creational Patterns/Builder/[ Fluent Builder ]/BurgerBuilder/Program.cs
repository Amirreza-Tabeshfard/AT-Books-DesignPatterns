public static class Program {
    public static void Main() {
        Burger item = new BurgerBuilder().WithBun().WithPatty().WithToppings().Build();
        Console.WriteLine(item.Describe());
    }
}
