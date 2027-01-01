public static class CompositionRoot {
    public static ThemedWindow CreateWindow() {
        IUiThemeFactory factory = new LightUIFactory();
        return new ThemedWindow(factory);
    }
}
