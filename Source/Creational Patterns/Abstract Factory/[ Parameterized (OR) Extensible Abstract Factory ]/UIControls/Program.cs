public static class Program {
    public static void Main() {
        var registry = new UIFactoryRegistry();
        registry.Register(UIFamily.Light, () => new LightUIFactory());
        registry.Register(UIFamily.Dark, () => new DarkUIFactory());
        registry.Register(UIFamily.HighContrast, () => new HighContrastUIFactory());
        var client = new ThemedWindow();
        client.Render(registry.Create(UIFamily.Light));
    }
}
