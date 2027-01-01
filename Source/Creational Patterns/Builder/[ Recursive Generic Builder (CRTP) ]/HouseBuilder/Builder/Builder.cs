public abstract class Builder<TSelf> where TSelf : Builder<TSelf> {
    protected readonly House Product = new();
    protected TSelf Add(string component) {
        Product.Components.Add(component);
        return (TSelf) this;
    }
    public House Build() => Product.Copy();
}
