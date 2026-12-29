public interface IPrototype<T> {
    T Clone(Dictionary<object, object> visited);
}

public sealed class DocumentMetadata {
    public string Author {
        get;
        set;
    } = "A. Reader";
    public Document? Owner {
        get;
        set;
    }
    public DocumentMetadata Clone(Dictionary<object, object> visited) {
        if (visited.TryGetValue(this, out object? existing)) return (DocumentMetadata) existing;
        var copy = new DocumentMetadata {
            Author = Author
        };
        visited[this] = copy;
        copy.Owner = Owner?.Clone(visited);
        return copy;
    }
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
    public Document Clone(Dictionary<object, object> visited) {
        if (visited.TryGetValue(this, out object? existing)) return (Document) existing;
        var copy = new Document {
            Title = Title
        };
        visited[this] = copy;
        copy.Metadata = Metadata.Clone(visited);
        return copy;
    }
    public Document Clone() => Clone(new Dictionary<object, object>(ReferenceEqualityComparer.Instance));
}

public static class Program {
    public static void Main() {
        Document original = new();
        original.Metadata.Owner = original;
        Document copy = original.Clone();
        Console.WriteLine($"Cycle preserved in clone: {ReferenceEquals(copy, copy.Metadata.Owner)}");
        Console.WriteLine($"Clone is independent: {!ReferenceEquals(original, copy)}");
    }
}
