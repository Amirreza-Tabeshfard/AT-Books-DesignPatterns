public sealed class LightUIFactory : IUiThemeFactory {
    public IButton CreateButton() => new LightButton();
    public ICheckbox CreateCheckbox() => new LightCheckbox();
    public ITextBox CreateTextBox() => new LightTextBox();
}
