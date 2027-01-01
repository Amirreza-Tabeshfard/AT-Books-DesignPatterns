public sealed class HouseBuilder {
    private readonly string _foundation;
    private readonly string _walls;
    private readonly string _roof;
    public HouseBuilder() : this(string.Empty, string.Empty, string.Empty) {
    }
    private HouseBuilder(string foundation, string walls, string roof) {
        _foundation = foundation;
        _walls = walls;
        _roof = roof;
    }
    public HouseBuilder WithFoundation() => new HouseBuilder("Reinforced foundation", _walls, _roof);
    public HouseBuilder WithWalls() => new HouseBuilder(_foundation, "Brick walls", _roof);
    public HouseBuilder WithRoof() => new HouseBuilder(_foundation, _walls, "Tile roof");
    public House Build() => new(_foundation, _walls, _roof);
}
