public static class Program {
    public static void Main() {
        var registry = new CarFactoryRegistry();
        registry.Register(CarFamily.Electric, () => new ElectricCarFactory());
        registry.Register(CarFamily.Combustion, () => new CombustionCarFactory());
        var client = new CarAssemblyLine();
        client.Render(registry.Create(CarFamily.Electric));
    }
}
