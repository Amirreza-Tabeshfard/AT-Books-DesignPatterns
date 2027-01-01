public sealed class HouseBuilder : Builder<HouseBuilder> {
    public HouseBuilder WithFoundation() => Add("Reinforced foundation");
    public HouseBuilder WithWalls() => Add("Brick walls");
    public HouseBuilder WithRoof() => Add("Tile roof");
}
