public sealed class ModernFurnitureFactory : IFamilyFactory<ModernChair, ModernSofa, ModernCoffeeTable> {
    public ModernChair CreateChair() => new();
    public ModernSofa CreateSofa() => new();
    public ModernCoffeeTable CreateCoffeeTable() => new();
}
