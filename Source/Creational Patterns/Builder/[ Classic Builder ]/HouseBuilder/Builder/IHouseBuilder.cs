public interface IHouseBuilder {
    void Reset();
    void WithFoundation();
    void WithWalls();
    void WithRoof();
    House GetResult();
}
