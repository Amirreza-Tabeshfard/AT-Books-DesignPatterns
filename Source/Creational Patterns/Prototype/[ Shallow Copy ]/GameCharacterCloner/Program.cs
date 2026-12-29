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
    public GameCharacter Clone() => (GameCharacter) MemberwiseClone();
}

public static class Program {
    public static void Main() {
        GameCharacter original = new();
        GameCharacter copy = original.Clone();
        copy.Name = "Clone Knight";
        copy.Stats.Health = 50;
        copy.Inventory.Add("Potion");
        Console.WriteLine($"Stats shared: {ReferenceEquals(original.Stats, copy.Stats)}");
        Console.WriteLine($"Inventory shared: {ReferenceEquals(original.Inventory, copy.Inventory)}");
        Console.WriteLine("Original health after clone mutation: " + original.Stats.Health);
    }
}
