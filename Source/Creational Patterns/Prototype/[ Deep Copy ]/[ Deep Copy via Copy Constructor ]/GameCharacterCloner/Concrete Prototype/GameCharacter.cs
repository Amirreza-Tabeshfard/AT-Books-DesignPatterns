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
