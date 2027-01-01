public sealed class Shape {
    public string Name {
        get;
        set;
    } = "Circle";
    public Shape? LinkedShape {
        get;
        set;
    }
    public Shape Clone(Dictionary<object, object> visited) {
        if (visited.TryGetValue(this, out object? found)) return (Shape) found;
        var copy = new Shape {
            Name = Name
        };
        visited[this] = copy;
        copy.LinkedShape = LinkedShape?.Clone(visited);
        return copy;
    }
    public Shape Clone() => Clone(new Dictionary<object, object>(ReferenceEqualityComparer.Instance));
}
