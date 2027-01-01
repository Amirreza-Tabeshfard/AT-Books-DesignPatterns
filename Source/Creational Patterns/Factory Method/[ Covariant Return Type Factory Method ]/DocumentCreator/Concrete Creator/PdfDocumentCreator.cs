public sealed class PdfDocumentCreator : DocumentCreator {
    protected override PdfDocument CreateDocument() => new PdfDocument();
}
