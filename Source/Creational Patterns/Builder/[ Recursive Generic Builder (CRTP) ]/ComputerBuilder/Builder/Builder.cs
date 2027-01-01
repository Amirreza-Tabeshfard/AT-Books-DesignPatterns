public abstract class Builder<TSelf> where TSelf : Builder<TSelf> {
    protected readonly Computer Product = new();
    protected TSelf Add(string component) {
        Product.Components.Add(component);
        return (TSelf) this;
    }
    public Computer Build() => Product.Copy();
}
