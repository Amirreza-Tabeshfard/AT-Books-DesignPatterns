public static class Program {
    public static void Main() {
        var director = new HouseDirector();
        var first = director.BuildStandard(new StandardHouseBuilder());
        var second = director.BuildStandard(new AlternativeHouseBuilder());
        Console.WriteLine("Standard: " + first.Describe());
        Console.WriteLine("Alternative: " + second.Describe());
    }
}
