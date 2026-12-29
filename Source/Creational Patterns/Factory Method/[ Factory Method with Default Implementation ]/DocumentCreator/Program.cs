public interface IDocument {
    string Process(string value);
}

public sealed class PdfDocument : IDocument {
    public string Process(string value) => $"{value} exported as PDF.";
}

public sealed class WordDocument : IDocument {
    public string Process(string value) => $"{value} exported as Word.";
}

public class DocumentCreator {
    protected virtual IDocument CreateDocument() => new PdfDocument();
    public string Publish(string value) => CreateDocument().Process(value);
}

public sealed class WordDocumentCreator : DocumentCreator {
    protected override IDocument CreateDocument() => new WordDocument();
}

public sealed class DocumentPublishingApp {
    public void Run(DocumentCreator creator, string value) => Console.WriteLine(creator.Publish(value));
}

public static class Program {
    public static void Main() {
        var app = new DocumentPublishingApp();
        app.Run(new DocumentCreator(), "Design Patterns Guide (default Creator)");
        app.Run(new WordDocumentCreator(), "Design Patterns Guide (overridden Creator)");
    }
}
