public sealed class LightUIFactory : IFamilyFactory<LightButton, LightCheckbox, LightTextBox> {
    public LightButton CreateButton() => new();
    public LightCheckbox CreateCheckbox() => new();
    public LightTextBox CreateTextBox() => new();
}
