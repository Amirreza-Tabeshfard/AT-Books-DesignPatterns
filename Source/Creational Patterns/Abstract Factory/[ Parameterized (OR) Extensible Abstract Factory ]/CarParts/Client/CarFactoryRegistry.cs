public sealed class CarFactoryRegistry {
    private readonly Dictionary<CarFamily, Func<ICarPartsFactory>>_registrations = new();
    public void Register(CarFamily family, Func<ICarPartsFactory> factory) => _registrations[family] = factory;
    public ICarPartsFactory Create(CarFamily family) => _registrations.TryGetValue(family, out var factory) ? factory() : throw new InvalidOperationException($"No factory registered for {family}.");
}
