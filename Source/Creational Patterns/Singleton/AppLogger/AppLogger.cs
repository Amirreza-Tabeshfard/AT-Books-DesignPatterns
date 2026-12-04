namespace ATBooks.DesignPatterns.Creational.Singleton;

public sealed class AppLogger
{
    private static readonly Lazy<AppLogger> _instance = new(() => new AppLogger());
    public static AppLogger Instance => _instance.Value;

    private AppLogger() { }

    public void Log(string message) => Console.WriteLine($"[LOG] {DateTime.Now:HH:mm:ss} - {message}");

}