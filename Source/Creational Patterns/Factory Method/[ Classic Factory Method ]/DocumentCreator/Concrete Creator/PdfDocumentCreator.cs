public sealed class PdfDocumentCreator : DocumentCreator {
    protected override IDocument CreateDocument() => new PdfDocument();
}
