public interface IDocument {
    string Process(string value);
}

public sealed class PdfDocument : IDocument {
    public string Process(string value) => $"{value} exported as PDF.";
}

public sealed class WordDocument : IDocument {
    public string Process(string value) => $"{value} exported as Word.";
}

public enum DocumentKind {
    First, Second
}

public sealed class DocumentCreator {
    public IDocument CreateDocument(DocumentKind kind) => kind switch {
        DocumentKind.First => new PdfDocument(), DocumentKind.Second => new WordDocument(), _ => throw new ArgumentOutOfRangeException(nameof (kind))
    };
    public string Publish(DocumentKind kind, string value) => CreateDocument(kind).Process(value);
}

public sealed class DocumentPublishingApp {
    public void Run(DocumentCreator creator, string value) {
        Console.WriteLine(creator.Publish(DocumentKind.First, value));
        Console.WriteLine(creator.Publish(DocumentKind.Second, value));
    }
}

public static class Program {
    public static void Main() => new DocumentPublishingApp().Run(new DocumentCreator(), "Design Patterns Guide");
}
