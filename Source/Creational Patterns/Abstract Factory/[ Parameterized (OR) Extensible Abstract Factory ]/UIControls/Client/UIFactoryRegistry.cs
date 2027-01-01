public sealed class UIFactoryRegistry {
    private readonly Dictionary<UIFamily, Func<IUiThemeFactory>>_registrations = new();
    public void Register(UIFamily family, Func<IUiThemeFactory> factory) => _registrations[family] = factory;
    public IUiThemeFactory Create(UIFamily family) => _registrations.TryGetValue(family, out var factory) ? factory() : throw new InvalidOperationException($"No factory registered for {family}.");
}
