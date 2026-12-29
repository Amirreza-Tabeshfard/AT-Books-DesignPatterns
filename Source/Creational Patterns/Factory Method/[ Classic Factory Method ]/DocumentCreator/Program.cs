public interface IDocument {
    string Export(string value);
}

public sealed class PdfDocument : IDocument {
    public string Export(string value) => $"{value} exported as PDF.";
}

public sealed class WordDocument : IDocument {
    public string Export(string value) => $"{value} exported as Word.";
}

public abstract class DocumentCreator {
    protected abstract IDocument CreateDocument();
    public string Publish(string value) {
        IDocument product = CreateDocument();
        return product.Export(value);
    }
}

public sealed class PdfDocumentCreator : DocumentCreator {
    protected override IDocument CreateDocument() => new PdfDocument();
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
        app.Run(new PdfDocumentCreator(), "Design Patterns Guide");
        app.Run(new WordDocumentCreator(), "Design Patterns Guide");
    }
}
