public sealed class GameCharacter {
    private readonly CopyOnWriteBox<CharacterData> _data;
    public GameCharacter() : this(new CopyOnWriteBox<CharacterData>(new CharacterData())) {
    }
    private GameCharacter(CopyOnWriteBox<CharacterData> data) => _data = data;
    public GameCharacter Clone() => new(_data.Share());
    public void AddItem(string item) => _data.Mutate(x => x.DeepCopy(), x => x.Inventory.Add(item));
    public string Describe() => _data.Read().Name + " (HP " + _data.Read().Health + "): " + string.Join(", ", _data.Read().Inventory);
}
