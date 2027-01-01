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
