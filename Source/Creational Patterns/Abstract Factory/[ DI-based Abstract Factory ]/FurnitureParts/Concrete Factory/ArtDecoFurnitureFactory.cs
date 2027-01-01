public sealed class ArtDecoFurnitureFactory : IFurnitureFactory {
    public IChair CreateChair() => new ArtDecoChair();
    public ISofa CreateSofa() => new ArtDecoSofa();
    public ICoffeeTable CreateCoffeeTable() => new ArtDecoCoffeeTable();
}
