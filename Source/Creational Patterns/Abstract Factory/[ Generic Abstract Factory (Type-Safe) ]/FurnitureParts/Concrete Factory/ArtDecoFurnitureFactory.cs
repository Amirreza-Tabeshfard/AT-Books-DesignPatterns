public sealed class ArtDecoFurnitureFactory : IFamilyFactory<ArtDecoChair, ArtDecoSofa, ArtDecoCoffeeTable> {
    public ArtDecoChair CreateChair() => new();
    public ArtDecoSofa CreateSofa() => new();
    public ArtDecoCoffeeTable CreateCoffeeTable() => new();
}
