public sealed class DarkUIFactory : IFamilyFactory<DarkButton, DarkCheckbox, DarkTextBox> {
    public DarkButton CreateButton() => new();
    public DarkCheckbox CreateCheckbox() => new();
    public DarkTextBox CreateTextBox() => new();
}
