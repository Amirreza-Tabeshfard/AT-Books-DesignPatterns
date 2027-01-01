public sealed record GameCharacter(string Name, CharacterStats Stats, string ClassName) : IPrototype<GameCharacter> {
    public GameCharacter CreateCopy() => this with {
        Stats = Stats with {
        }
    };
}
