public sealed class AppCache {
    private readonly Dictionary<string, string> _items = new Dictionary<string, string>();
    public void Set(string key, string value) => _items[key] = value;
    public string? Get(string key) => _items.TryGetValue(key, out var value) ? value : null;
}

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

public sealed class AppCacheClient {
    private readonly AppCache _service;
    public AppCacheClient(AppCache service) => _service = service;
    public void Run() {
        var instance = _service;
        instance.Set("theme", "dark");
        Console.WriteLine(instance.Get("theme"));
    }
}

public static class Program {
    public static void Main() {
        var container = new SimpleContainer();
        container.AddSingleton(() => new AppCache());
        var first = container.GetRequiredService<AppCache>();
        var second = container.GetRequiredService<AppCache>();
        Console.WriteLine($"Same container-managed instance: {ReferenceEquals(first, second)}");
        new AppCacheClient(first).Run();
    }
}
