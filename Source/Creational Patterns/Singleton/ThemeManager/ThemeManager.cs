namespace ATBooks.DesignPatterns.Creational.Singleton;

public sealed class ThemeManager
{
    private static readonly Lazy<ThemeManager> _instance = new(() => new ThemeManager());
    public static ThemeManager Instance => _instance.Value;

    private ThemeManager() { }

    public string CurrentTheme { get; private set; } = "Light";
    public void SetTheme(string theme) => CurrentTheme = theme;
}