public abstract class Builder<TSelf> where TSelf : Builder<TSelf> {
    protected readonly Burger Product = new();
    protected TSelf Add(string component) {
        Product.Components.Add(component);
        return (TSelf) this;
    }
    public Burger Build() => Product.Copy();
}
