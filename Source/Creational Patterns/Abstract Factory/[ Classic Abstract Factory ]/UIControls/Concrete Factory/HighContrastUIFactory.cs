public sealed class HighContrastUIFactory : IUiThemeFactory {
    public IButton CreateButton() => new HighContrastButton();
    public ICheckbox CreateCheckbox() => new HighContrastCheckbox();
    public ITextBox CreateTextBox() => new HighContrastTextBox();
}
