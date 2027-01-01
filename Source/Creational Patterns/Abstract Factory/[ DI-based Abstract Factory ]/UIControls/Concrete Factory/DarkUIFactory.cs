public sealed class DarkUIFactory : IUiThemeFactory {
    public IButton CreateButton() => new DarkButton();
    public ICheckbox CreateCheckbox() => new DarkCheckbox();
    public ITextBox CreateTextBox() => new DarkTextBox();
}
