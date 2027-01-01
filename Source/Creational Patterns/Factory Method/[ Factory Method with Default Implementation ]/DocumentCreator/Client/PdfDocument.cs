public sealed class PdfDocument : IDocument {
    public string Process(string value) => $"{value} exported as PDF.";
}
