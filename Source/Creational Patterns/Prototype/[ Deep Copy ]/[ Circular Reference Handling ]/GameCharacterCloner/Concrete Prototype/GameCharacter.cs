public sealed class GameCharacter {
    public string Name {
        get;
        set;
    } = "Knight";
    public GameCharacter? Rival {
        get;
        set;
    }
    public GameCharacter Clone(Dictionary<object, object> visited) {
        if (visited.TryGetValue(this, out object? existing)) return (GameCharacter) existing;
        var copy = new GameCharacter {
            Name = Name
        };
        visited[this] = copy;
        copy.Rival = Rival?.Clone(visited);
        return copy;
    }
    public GameCharacter Clone() => Clone(new Dictionary<object, object>(ReferenceEqualityComparer.Instance));
}
