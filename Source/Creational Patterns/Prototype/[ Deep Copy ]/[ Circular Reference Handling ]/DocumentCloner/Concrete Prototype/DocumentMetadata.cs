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
