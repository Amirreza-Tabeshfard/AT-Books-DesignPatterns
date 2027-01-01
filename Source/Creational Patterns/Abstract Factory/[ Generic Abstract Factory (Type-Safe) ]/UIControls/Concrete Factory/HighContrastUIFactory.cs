public sealed class HighContrastUIFactory : IFamilyFactory<HighContrastButton, HighContrastCheckbox, HighContrastTextBox> {
    public HighContrastButton CreateButton() => new();
    public HighContrastCheckbox CreateCheckbox() => new();
    public HighContrastTextBox CreateTextBox() => new();
}
