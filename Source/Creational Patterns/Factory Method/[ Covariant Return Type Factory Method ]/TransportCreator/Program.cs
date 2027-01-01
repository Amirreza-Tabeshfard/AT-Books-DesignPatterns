public static class Program {
    public static void Main() {
        var app = new LogisticsApp();
        app.Run(new RoadLogistics(), "Books");
        app.Run(new SeaLogistics(), "Books");
    }
}
