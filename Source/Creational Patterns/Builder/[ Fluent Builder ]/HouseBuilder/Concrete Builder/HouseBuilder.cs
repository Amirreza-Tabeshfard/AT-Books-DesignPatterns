public sealed class HouseBuilder {
    private readonly House _product = new();
    public HouseBuilder WithFoundation() {
        _product.Components.Add("Reinforced foundation");
        return this;
    }
    public HouseBuilder WithWalls() {
        _product.Components.Add("Brick walls");
        return this;
    }
    public HouseBuilder WithRoof() {
        _product.Components.Add("Tile roof");
        return this;
    }
    public House Build() => _product.Copy();
}
