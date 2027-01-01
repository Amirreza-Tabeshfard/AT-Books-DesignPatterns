public abstract class DocumentCreator {
    protected abstract Document CreateDocument();
    public string Publish(string value) => CreateDocument().Process(value);
}
