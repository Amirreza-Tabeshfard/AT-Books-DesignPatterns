public static class Program {
    public static void Main() {
        Burger item = BurgerBuilder.Start().WithBun().WithPatty().WithToppings().Build();
        Console.WriteLine(item.Describe());
    }
}
