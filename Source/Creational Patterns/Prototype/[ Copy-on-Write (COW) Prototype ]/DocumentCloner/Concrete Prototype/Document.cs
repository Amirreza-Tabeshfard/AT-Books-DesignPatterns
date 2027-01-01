public sealed class Document {
    private readonly CopyOnWriteBox<DocumentData> _data;
    public Document() : this(new CopyOnWriteBox<DocumentData>(new DocumentData())) {
    }
    private Document(CopyOnWriteBox<DocumentData> data) => _data = data;
    public Document Clone() => new(_data.Share());
    public string Title => _data.Read().Title;
    public void AddTag(string tag) => _data.Mutate(x => x.DeepCopy(), x => x.Tags.Add(tag));
    public string Describe() => _data.Read().Title + ": " + string.Join(", ", _data.Read().Tags);
}
