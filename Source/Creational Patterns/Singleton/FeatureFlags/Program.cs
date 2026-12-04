using ATBooks.DesignPatterns.Creational.Singleton;

FeatureFlags.Instance.Enable("NewCheckout");
Console.WriteLine($"NewCheckout: {FeatureFlags.Instance.IsEnabled("NewCheckout")}");
Console.WriteLine($"BetaDashboard: {FeatureFlags.Instance.IsEnabled("BetaDashboard")}");