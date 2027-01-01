public sealed class AppSettingsClient {
    private readonly AppSettings _service;
    public AppSettingsClient(AppSettings service) => _service = service;
    public void Run() {
        var instance = _service;
        instance.Set("theme", "dark");
        Console.WriteLine("Theme: " + instance.Get("theme"));
    }
}
