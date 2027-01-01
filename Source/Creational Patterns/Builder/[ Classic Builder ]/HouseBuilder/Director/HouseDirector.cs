public sealed class HouseDirector {
    public House BuildStandard(IHouseBuilder builder) {
        builder.Reset();
        builder.WithFoundation();
        builder.WithWalls();
        builder.WithRoof();
        return builder.GetResult();
    }
}
