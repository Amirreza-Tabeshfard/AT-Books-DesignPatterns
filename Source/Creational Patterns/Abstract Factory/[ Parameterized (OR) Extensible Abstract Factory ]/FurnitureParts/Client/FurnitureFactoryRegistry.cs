public sealed class FurnitureFactoryRegistry {
    private readonly Dictionary<FurnitureFamily, Func<IFurnitureFactory>>_registrations = new();
    public void Register(FurnitureFamily family, Func<IFurnitureFactory> factory) => _registrations[family] = factory;
    public IFurnitureFactory Create(FurnitureFamily family) => _registrations.TryGetValue(family, out var factory) ? factory() : throw new InvalidOperationException($"No factory registered for {family}.");
}
