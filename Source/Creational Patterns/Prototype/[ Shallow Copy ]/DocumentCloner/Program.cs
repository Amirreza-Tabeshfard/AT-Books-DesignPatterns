public interface IPrototype<T> {
    T Clone();
}

public sealed class DocumentMetadata {
    public string Author {
        get;
        set;
    } = "A. Reader";
}

public sealed class Document : IPrototype<Document> {
    public string Title {
        get;
        set;
    } = "Creational Patterns";
    public DocumentMetadata Metadata {
        get;
        set;
    } = new();
    public List<string> Tags {
        get;
        set;
    } = new() {
        "C#", "UML"
    };
    public Document Clone() => (Document) MemberwiseClone();
}

public static class Program {
    public static void Main() {
        Document original = new();
        Document copy = original.Clone();
        copy.Title = "Copied Guide";
        copy.Metadata.Author = "New Author";
        copy.Tags.Add("Prototype");
        Console.WriteLine($"Different root objects: {!ReferenceEquals(original, copy)}");
        Console.WriteLine($"Shared Metadata: {ReferenceEquals(original.Metadata, copy.Metadata)}");
        Console.WriteLine($"Shared Tags: {ReferenceEquals(original.Tags, copy.Tags)}");
        Console.WriteLine("The root is copied, but nested references remain shared.");
    }
}
