public abstract class Document {
    public abstract string Process(string value);
}

public sealed class PdfDocument : Document {
    public override string Process(string value) => $"{value} exported as PDF.";
}

public sealed class WordDocument : Document {
    public override string Process(string value) => $"{value} exported as Word.";
}

public abstract class DocumentCreator {
    protected abstract Document CreateDocument();
    public string Publish(string value) => CreateDocument().Process(value);
}

public sealed class PdfDocumentCreator : DocumentCreator {
    protected override PdfDocument CreateDocument() => new PdfDocument();
}

public sealed class WordDocumentCreator : DocumentCreator {
    protected override WordDocument CreateDocument() => new WordDocument();
}

public sealed class DocumentPublishingApp {
    public void Run(DocumentCreator creator, string value) => Console.WriteLine(creator.Publish(value));
}

public static class Program {
    public static void Main() {
        var app = new DocumentPublishingApp();
        app.Run(new PdfDocumentCreator(), "Design Patterns Guide");
        app.Run(new WordDocumentCreator(), "Design Patterns Guide");
    }
}
