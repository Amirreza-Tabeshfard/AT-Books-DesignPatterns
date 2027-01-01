public static class Program {
    public static void Main() {
        var director = new BurgerDirector();
        var first = director.BuildStandard(new StandardBurgerBuilder());
        var second = director.BuildStandard(new AlternativeBurgerBuilder());
        Console.WriteLine("Standard: " + first.Describe());
        Console.WriteLine("Alternative: " + second.Describe());
    }
}
