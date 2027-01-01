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
