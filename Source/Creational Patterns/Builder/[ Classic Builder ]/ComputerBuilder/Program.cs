public static class Program {
    public static void Main() {
        var director = new ComputerDirector();
        var first = director.BuildStandard(new StandardComputerBuilder());
        var second = director.BuildStandard(new AlternativeComputerBuilder());
        Console.WriteLine("Standard: " + first.Describe());
        Console.WriteLine("Alternative: " + second.Describe());
    }
}
