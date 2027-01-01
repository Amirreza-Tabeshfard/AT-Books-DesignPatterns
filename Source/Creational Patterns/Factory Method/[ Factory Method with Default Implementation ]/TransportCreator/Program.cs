public static class Program {
    public static void Main() {
        var app = new LogisticsApp();
        app.Run(new Logistics(), "Books (default Creator)");
        app.Run(new SeaLogistics(), "Books (overridden Creator)");
    }
}
