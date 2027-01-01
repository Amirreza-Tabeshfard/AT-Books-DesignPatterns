public static class Program {
    public static void Main() {
        House item = new HouseBuilder().WithFoundation().WithWalls().WithRoof().Build();
        Console.WriteLine(item.Describe());
    }
}
