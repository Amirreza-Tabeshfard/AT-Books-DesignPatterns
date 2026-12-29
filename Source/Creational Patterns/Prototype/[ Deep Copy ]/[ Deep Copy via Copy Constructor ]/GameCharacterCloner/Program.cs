public interface IPrototype<T> {
    T Clone();
}

public sealed class CharacterStats {
    public int Health {
        get;
        set;
    }
    public int Level {
        get;
        set;
    }
    public CharacterStats(int health, int level) {
        Health = health;
        Level = level;
    }
    public CharacterStats(CharacterStats s) : this(s.Health, s.Level) {
    }
}

public sealed class GameCharacter : IPrototype<GameCharacter> {
    public string Name {
        get;
        set;
    } = "Knight";
    public CharacterStats Stats {
        get;
        set;
    } = new(100, 3);
    public List<string> Inventory {
        get;
        set;
    } = new() {
        "Sword", "Shield"
    };
    public GameCharacter() {
    }
    private GameCharacter(GameCharacter s) {
        Name = s.Name;
        Stats = new CharacterStats(s.Stats);
        Inventory = new List<string>(s.Inventory);
    }
    public GameCharacter Clone() => new(this);
}

public static class Program {
    public static void Main() {
        GameCharacter original = new();
        GameCharacter copy = original.Clone();
        copy.Stats.Health = 25;
        copy.Inventory.Add("Potion");
        Console.WriteLine($"Independent nested state: {!ReferenceEquals(original.Stats,copy.Stats) && !ReferenceEquals(original.Inventory,copy.Inventory)}");
        Console.WriteLine("Original health: " + original.Stats.Health);
    }
}
