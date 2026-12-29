public interface IPrototype<T> {
    T Clone();
}

public sealed class DocumentMetadata {
    public string Author {
        get;
        set;
    }
    public DocumentMetadata(string author) => Author = author;
    public DocumentMetadata(DocumentMetadata source) => Author = source.Author;
}

public sealed class Document : IPrototype<Document> {
    public string Title {
        get;
        set;
    }
    public DocumentMetadata Metadata {
        get;
        set;
    }
    public List<string> Tags {
        get;
        set;
    }
    public Document() {
        Title = "Creational Patterns";
        Metadata = new("A. Reader");
        Tags = new() {
            "C#", "UML"
        };
    }
    private Document(Document source) {
        Title = source.Title;
        Metadata = new DocumentMetadata(source.Metadata);
        Tags = new List<string>(source.Tags);
    }
    public Document Clone() => new(this);
}

public static class Program {
    public static void Main() {
        Document original = new();
        Document copy = original.Clone();
        copy.Metadata.Author = "Copy Author";
        copy.Tags.Add("Prototype");
        Console.WriteLine($"Metadata shared: {ReferenceEquals(original.Metadata, copy.Metadata)}");
        Console.WriteLine($"Tags shared: {ReferenceEquals(original.Tags, copy.Tags)}");
        Console.WriteLine($"Original author remains: {original.Metadata.Author}");
    }
}
