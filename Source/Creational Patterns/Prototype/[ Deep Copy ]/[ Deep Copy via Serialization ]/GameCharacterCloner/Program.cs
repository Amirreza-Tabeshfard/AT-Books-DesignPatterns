public interface IPrototype<T> {
    T Clone();
}

public sealed class CharacterStats {
    public int Health {
        get;
        set;
    } = 100;
    public int Level {
        get;
        set;
    } = 3;
}

public sealed class GameCharacter : IPrototype<GameCharacter> {
    private static readonly global::System.Text.Json.JsonSerializerOptions Options = new() {
        ReferenceHandler = global::System.Text.Json.Serialization.ReferenceHandler.Preserve
    };
    public string Name {
        get;
        set;
    } = "Knight";
    public CharacterStats Stats {
        get;
        set;
    } = new();
    public List<string> Inventory {
        get;
        set;
    } = new() {
        "Sword", "Shield"
    };
    public GameCharacter Clone() {
        string json = global::System.Text.Json.JsonSerializer.Serialize(this, Options);
        return global::System.Text.Json.JsonSerializer.Deserialize<GameCharacter>(json, Options)!;
    }
}

public static class Program {
    public static void Main() {
        GameCharacter original = new();
        GameCharacter copy = original.Clone();
        copy.Inventory.Add("Potion");
        copy.Stats.Health = 40;
        Console.WriteLine($"Deep copy: {!ReferenceEquals(original.Stats,copy.Stats) && !ReferenceEquals(original.Inventory,copy.Inventory)}");
        Console.WriteLine("Original health: " + original.Stats.Health);
    }
}
