public sealed class StandardHouseBuilder : IHouseBuilder {
    private House _product = new();
    public void Reset() => _product = new House();
    public void WithFoundation() => _product.Components.Add("Reinforced foundation");
    public void WithWalls() => _product.Components.Add("Brick walls");
    public void WithRoof() => _product.Components.Add("Tile roof");
    public House GetResult() {
        var result = _product.Copy();
        Reset();
        return result;
    }
}
