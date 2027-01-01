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
