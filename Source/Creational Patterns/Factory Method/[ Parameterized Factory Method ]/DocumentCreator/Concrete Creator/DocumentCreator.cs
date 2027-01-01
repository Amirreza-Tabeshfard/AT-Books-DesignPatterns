public sealed class DocumentCreator {
    public IDocument CreateDocument(DocumentKind kind) => kind switch {
        DocumentKind.First => new PdfDocument(), DocumentKind.Second => new WordDocument(), _ => throw new ArgumentOutOfRangeException(nameof (kind))
    };
    public string Publish(DocumentKind kind, string value) => CreateDocument(kind).Process(value);
}
