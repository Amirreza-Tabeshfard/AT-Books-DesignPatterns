public class DocumentCreator {
    protected virtual IDocument CreateDocument() => new PdfDocument();
    public string Publish(string value) => CreateDocument().Process(value);
}
