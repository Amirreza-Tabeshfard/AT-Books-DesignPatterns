public sealed class DocumentData {
    public string Title = "Creational Patterns";
    public List<string> Tags = new() {
        "C#", "UML"
    };
    public DocumentData DeepCopy() {
        var copy = new DocumentData {
            Title = Title, Tags = new List<string>(Tags)
        };
        return copy;
    }
}
