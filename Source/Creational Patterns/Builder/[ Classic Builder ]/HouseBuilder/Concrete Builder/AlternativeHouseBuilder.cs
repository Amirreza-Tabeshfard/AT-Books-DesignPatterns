public sealed class AlternativeHouseBuilder : IHouseBuilder {
    private House _product = new();
    public void Reset() => _product = new House();
    public void WithFoundation() => _product.Components.Add("Stone foundation");
    public void WithWalls() => _product.Components.Add("Stone walls");
    public void WithRoof() => _product.Components.Add("Slate roof");
    public House GetResult() {
        var result = _product.Copy();
        Reset();
        return result;
    }
}
