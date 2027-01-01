public sealed class HouseBuilder {
    private readonly List<Action<House>>_steps = new();
    public HouseBuilder WithFoundation() {
        _steps.Add(item => item.Components.Add("Reinforced foundation"));
        return this;
    }
    public HouseBuilder WithWalls() {
        _steps.Add(item => item.Components.Add("Brick walls"));
        return this;
    }
    public HouseBuilder WithRoof() {
        _steps.Add(item => item.Components.Add("Tile roof"));
        return this;
    }
    public House Build() {
        var item = new House();
        foreach (Action<House> step in _steps) step(item);
        return item;
    }
}
