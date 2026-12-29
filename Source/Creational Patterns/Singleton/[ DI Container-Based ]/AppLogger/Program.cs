public sealed class AppLogger {
    private readonly List<string> _entries = new List<string>();
    public void Log(string message) {
        _entries.Add(message);
        Console.WriteLine("[LOG] " + message);
    }
    public int Count => _entries.Count;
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

public sealed class AppLoggerClient {
    private readonly AppLogger _service;
    public AppLoggerClient(AppLogger service) => _service = service;
    public void Run() {
        var instance = _service;
        instance.Log("Application started");
        Console.WriteLine("Entries: " + instance.Count);
    }
}

public static class Program {
    public static void Main() {
        var container = new SimpleContainer();
        container.AddSingleton(() => new AppLogger());
        var first = container.GetRequiredService<AppLogger>();
        var second = container.GetRequiredService<AppLogger>();
        Console.WriteLine($"Same container-managed instance: {ReferenceEquals(first, second)}");
        new AppLoggerClient(first).Run();
    }
}
