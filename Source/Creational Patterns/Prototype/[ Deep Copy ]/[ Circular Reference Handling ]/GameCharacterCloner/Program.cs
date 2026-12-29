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

public static class Program {
    public static void Main() {
        var hero = new GameCharacter {
            Name = "Hero"
        };
        var rival = new GameCharacter {
            Name = "Rival"
        };
        hero.Rival = rival;
        rival.Rival = hero;
        var copy = hero.Clone();
        Console.WriteLine($"Cycle preserved: {ReferenceEquals(copy,copy.Rival!.Rival)}");
        Console.WriteLine($"New graph: {!ReferenceEquals(hero,copy)}");
    }
}
