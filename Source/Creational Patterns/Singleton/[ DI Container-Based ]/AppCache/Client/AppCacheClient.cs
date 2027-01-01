public sealed class AppCacheClient {
    private readonly AppCache _service;
    public AppCacheClient(AppCache service) => _service = service;
    public void Run() {
        var instance = _service;
        instance.Set("theme", "dark");
        Console.WriteLine(instance.Get("theme"));
    }
}
