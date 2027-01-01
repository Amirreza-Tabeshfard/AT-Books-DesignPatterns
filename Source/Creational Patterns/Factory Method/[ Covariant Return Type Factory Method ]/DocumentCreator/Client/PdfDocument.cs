public sealed class PdfDocument : Document {
    public override string Process(string value) => $"{value} exported as PDF.";
}
