public sealed class Burger {
    public List<string> Components {
        get;
    } = new();
    public string Describe() => string.Join(" | ", Components);
    public Burger Copy() {
        var copy = new Burger();
        copy.Components.AddRange(Components);
        return copy;
    }
}
