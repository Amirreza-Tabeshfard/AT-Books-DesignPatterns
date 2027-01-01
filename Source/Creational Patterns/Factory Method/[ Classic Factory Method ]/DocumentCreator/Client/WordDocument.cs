public sealed class WordDocument : IDocument {
    public string Export(string value) => $"{value} exported as Word.";
}
