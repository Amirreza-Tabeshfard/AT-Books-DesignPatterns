using ATBooks.DesignPatterns.Creational.Singleton;

var settings = AppSettings.Instance;
settings.Language = "en-US";
Console.WriteLine($"Language: {AppSettings.Instance.Language}, Currency: {AppSettings.Instance.Currency}");
Console.WriteLine(ReferenceEquals(settings, AppSettings.Instance));