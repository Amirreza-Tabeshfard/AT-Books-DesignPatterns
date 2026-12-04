namespace ATBooks.DesignPatterns.Creational.Singleton;

public sealed class AppSettings
{
    private static readonly Lazy<AppSettings> _instance = new(() => new AppSettings());
    public static AppSettings Instance => _instance.Value;

    private AppSettings() { }

    public string Language { get; set; } = "en-US";
    public string Currency { get; set; } = "IRR";

}