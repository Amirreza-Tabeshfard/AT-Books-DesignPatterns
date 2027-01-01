public abstract class DocumentCreator {
    protected abstract IDocument CreateDocument();
    public string Publish(string value) {
        IDocument product = CreateDocument();
        return product.Export(value);
    }
}
