public static class Program {
    public static void Main() {
        var app = new DocumentPublishingApp();
        app.Run(new DocumentCreator(), "Design Patterns Guide (default Creator)");
        app.Run(new WordDocumentCreator(), "Design Patterns Guide (overridden Creator)");
    }
}
