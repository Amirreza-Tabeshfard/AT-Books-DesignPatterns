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
