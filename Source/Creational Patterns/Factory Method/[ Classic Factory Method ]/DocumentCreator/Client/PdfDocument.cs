public sealed class PdfDocument : IDocument {
    public string Export(string value) => $"{value} exported as PDF.";
}
