public sealed record Document(string Title, DocumentMetadata Metadata, string Category) : IPrototype<Document> {
    public Document CreateCopy() => this with {
        Metadata = Metadata with {
        }
    };
}
