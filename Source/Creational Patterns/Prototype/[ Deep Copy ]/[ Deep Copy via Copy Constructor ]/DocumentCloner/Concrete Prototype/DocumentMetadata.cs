public sealed class DocumentMetadata {
    public string Author {
        get;
        set;
    }
    public DocumentMetadata(string author) => Author = author;
    public DocumentMetadata(DocumentMetadata source) => Author = source.Author;
}
