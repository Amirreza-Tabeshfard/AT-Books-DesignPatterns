public sealed class WordDocumentCreator : DocumentCreator {
    protected override IDocument CreateDocument() => new WordDocument();
}
