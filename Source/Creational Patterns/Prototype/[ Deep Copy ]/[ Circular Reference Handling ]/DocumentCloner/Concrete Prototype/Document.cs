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
