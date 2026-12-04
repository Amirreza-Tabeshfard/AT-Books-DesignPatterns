using ATBooks.DesignPatterns.Creational.Singleton;

ThemeManager.Instance.SetTheme("Dark");
Console.WriteLine($"Current theme: {ThemeManager.Instance.CurrentTheme}");
Console.WriteLine(ReferenceEquals(ThemeManager.Instance, ThemeManager.Instance));