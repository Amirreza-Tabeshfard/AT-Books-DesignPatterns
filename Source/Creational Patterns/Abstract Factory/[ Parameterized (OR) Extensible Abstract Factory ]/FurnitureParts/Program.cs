public static class Program {
    public static void Main() {
        var registry = new FurnitureFactoryRegistry();
        registry.Register(FurnitureFamily.Modern, () => new ModernFurnitureFactory());
        registry.Register(FurnitureFamily.Victorian, () => new VictorianFurnitureFactory());
        registry.Register(FurnitureFamily.ArtDeco, () => new ArtDecoFurnitureFactory());
        var client = new FurnitureRoom();
        client.Render(registry.Create(FurnitureFamily.Modern));
    }
}
