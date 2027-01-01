public sealed class WordDocument : Document {
    public override string Process(string value) => $"{value} exported as Word.";
}
