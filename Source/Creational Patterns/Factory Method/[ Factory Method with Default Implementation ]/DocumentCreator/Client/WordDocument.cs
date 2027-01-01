public sealed class WordDocument : IDocument {
    public string Process(string value) => $"{value} exported as Word.";
}
