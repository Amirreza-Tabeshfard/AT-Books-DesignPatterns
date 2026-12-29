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

public static class Program {
    public static void Main() {
        var a = new Shape {
            Name = "Circle"
        };
        var b = new Shape {
            Name = "Rectangle"
        };
        a.LinkedShape = b;
        b.LinkedShape = a;
        var copy = a.Clone();
        Console.WriteLine($"Cycle preserved: {ReferenceEquals(copy,copy.LinkedShape!.LinkedShape)}");
    }
}
