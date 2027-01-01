public static class Program {
    public static void Main() {
        var item = new BurgerBuilder().WithBun().WithPatty().WithToppings().Build();
        Console.WriteLine(item.Describe());
    }
}
