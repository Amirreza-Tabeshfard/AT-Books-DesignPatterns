public sealed class AppLoggerClient {
    private readonly AppLogger _service;
    public AppLoggerClient(AppLogger service) => _service = service;
    public void Run() {
        var instance = _service;
        instance.Log("Application started");
        Console.WriteLine("Entries: " + instance.Count);
    }
}
