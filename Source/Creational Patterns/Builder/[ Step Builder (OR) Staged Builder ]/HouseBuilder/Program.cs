public static class Program {
    public static void Main() {
        House item = HouseBuilder.Start().WithFoundation().WithWalls().WithRoof().Build();
        Console.WriteLine(item.Describe());
    }
}
