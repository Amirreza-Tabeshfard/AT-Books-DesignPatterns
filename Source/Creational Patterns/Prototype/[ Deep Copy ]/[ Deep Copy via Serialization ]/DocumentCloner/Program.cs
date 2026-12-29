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
    private static readonly global::System.Text.Json.JsonSerializerOptions Options = new() {
        ReferenceHandler = global::System.Text.Json.Serialization.ReferenceHandler.Preserve
    };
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
    public Document Clone() {
        string json = global::System.Text.Json.JsonSerializer.Serialize(this, Options);
        return global::System.Text.Json.JsonSerializer.Deserialize<Document>(json, Options)!;
    }
}

public static class Program {
    public static void Main() {
        Document original = new();
        Document copy = original.Clone();
        copy.Tags.Add("Prototype");
        copy.Metadata.Author = "Copy Author";
        Console.WriteLine($"Deep copy: {!ReferenceEquals(original.Tags, copy.Tags) && !ReferenceEquals(original.Metadata, copy.Metadata)}");
        Console.WriteLine("Original tag count: " + original.Tags.Count);
    }
}
