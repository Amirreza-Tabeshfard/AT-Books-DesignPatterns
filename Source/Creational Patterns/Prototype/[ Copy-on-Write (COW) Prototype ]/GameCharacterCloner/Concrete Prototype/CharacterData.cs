public sealed class CharacterData {
    public string Name = "Knight";
    public int Health = 100;
    public List<string> Inventory = new() {
        "Sword", "Shield"
    };
    public CharacterData DeepCopy() => new() {
        Name = Name, Health = Health, Inventory = new List<string>(Inventory)
    };
}
