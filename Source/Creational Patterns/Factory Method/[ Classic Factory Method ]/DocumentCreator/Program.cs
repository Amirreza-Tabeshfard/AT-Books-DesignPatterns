public static class Program {
    public static void Main() {
        var app = new DocumentPublishingApp();
        app.Run(new PdfDocumentCreator(), "Design Patterns Guide");
        app.Run(new WordDocumentCreator(), "Design Patterns Guide");
    }
}
