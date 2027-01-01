public sealed class SimpleContainer {
    private readonly Dictionary<Type, Func<object>>_factories = new();
    private readonly Dictionary<Type, object> _instances = new();
    public void AddSingleton<TService>(Func<TService> factory) where TService : class => _factories[typeof (TService)] = () => factory();
    public TService GetRequiredService<TService>() where TService : class {
        lock (_instances) {
            if (!_instances.TryGetValue(typeof (TService), out object? instance)) {
                if (!_factories.TryGetValue(typeof (TService), out var factory)) throw new InvalidOperationException("Service is not registered.");
                instance = factory();
                _instances[typeof (TService)] = instance;
            }
            return (TService) instance;
        }
    }
}
