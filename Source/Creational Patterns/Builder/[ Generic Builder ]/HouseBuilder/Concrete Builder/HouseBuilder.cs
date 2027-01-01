public sealed class HouseBuilder {
    private readonly GenericBuilder<House> _inner = new(() => new House());
    public HouseBuilder WithFoundation() {
        _inner.AddStep(item => item.Components.Add("Reinforced foundation"));
        return this;
    }
    public HouseBuilder WithWalls() {
        _inner.AddStep(item => item.Components.Add("Brick walls"));
        return this;
    }
    public HouseBuilder WithRoof() {
        _inner.AddStep(item => item.Components.Add("Tile roof"));
        return this;
    }
    public House Build() => _inner.Build();
}
