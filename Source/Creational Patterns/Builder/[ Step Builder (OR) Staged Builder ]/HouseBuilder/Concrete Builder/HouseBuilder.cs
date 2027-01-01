public sealed class HouseBuilder : IHouseFirstStage, IHouseSecondStage, IHouseThirdStage, IHouseReadyStage {
    private readonly House _product = new();
    public static IHouseFirstStage Start() => new HouseBuilder();
    public IHouseSecondStage WithFoundation() {
        _product.Components.Add("Reinforced foundation");
        return this;
    }
    public IHouseThirdStage WithWalls() {
        _product.Components.Add("Brick walls");
        return this;
    }
    public IHouseReadyStage WithRoof() {
        _product.Components.Add("Tile roof");
        return this;
    }
    public House Build() => _product.Copy();
}
