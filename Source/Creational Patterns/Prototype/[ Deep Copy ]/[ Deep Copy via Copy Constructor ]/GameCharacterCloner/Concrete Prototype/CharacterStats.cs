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
