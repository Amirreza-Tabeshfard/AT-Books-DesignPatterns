public sealed class VictorianFurnitureFactory : IFamilyFactory<VictorianChair, VictorianSofa, VictorianCoffeeTable> {
    public VictorianChair CreateChair() => new();
    public VictorianSofa CreateSofa() => new();
    public VictorianCoffeeTable CreateCoffeeTable() => new();
}
