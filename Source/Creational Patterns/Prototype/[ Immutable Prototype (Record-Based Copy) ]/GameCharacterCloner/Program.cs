public interface IPrototype<T> {
    T CreateCopy();
}

public sealed record CharacterStats(int Health, int Level);
public sealed record GameCharacter(string Name, CharacterStats Stats, string ClassName) : IPrototype<GameCharacter> {
    public GameCharacter CreateCopy() => this with {
        Stats = Stats with {
        }
    };
}

public static class Program {
    public static void Main() {
        var original = new GameCharacter("Knight", new(100, 3), "Warrior");
        var copy = original.CreateCopy() with {
            Name = "Clone Knight"
        };
        Console.WriteLine(original);
        Console.WriteLine(copy);
    }
}
