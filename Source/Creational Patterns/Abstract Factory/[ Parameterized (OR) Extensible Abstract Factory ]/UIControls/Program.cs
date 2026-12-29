public interface IButton {
    string Click();
}

public interface ICheckbox {
    string Toggle();
}

public interface ITextBox {
    string EnterText();
}

public sealed class LightButton : IButton {
    public string Click() => "Light button clicked.";
}

public sealed class LightCheckbox : ICheckbox {
    public string Toggle() => "Light checkbox toggled.";
}

public sealed class LightTextBox : ITextBox {
    public string EnterText() => "Light text box accepts text.";
}

public sealed class DarkButton : IButton {
    public string Click() => "Dark button clicked.";
}

public sealed class DarkCheckbox : ICheckbox {
    public string Toggle() => "Dark checkbox toggled.";
}

public sealed class DarkTextBox : ITextBox {
    public string EnterText() => "Dark text box accepts text.";
}

public sealed class HighContrastButton : IButton {
    public string Click() => "HighContrast button clicked.";
}

public sealed class HighContrastCheckbox : ICheckbox {
    public string Toggle() => "HighContrast checkbox toggled.";
}

public sealed class HighContrastTextBox : ITextBox {
    public string EnterText() => "HighContrast text box accepts text.";
}

public interface IUiThemeFactory {
    IButton CreateButton();
    ICheckbox CreateCheckbox();
    ITextBox CreateTextBox();
}

public sealed class LightUIFactory : IUiThemeFactory {
    public IButton CreateButton() => new LightButton();
    public ICheckbox CreateCheckbox() => new LightCheckbox();
    public ITextBox CreateTextBox() => new LightTextBox();
}

public sealed class DarkUIFactory : IUiThemeFactory {
    public IButton CreateButton() => new DarkButton();
    public ICheckbox CreateCheckbox() => new DarkCheckbox();
    public ITextBox CreateTextBox() => new DarkTextBox();
}

public sealed class HighContrastUIFactory : IUiThemeFactory {
    public IButton CreateButton() => new HighContrastButton();
    public ICheckbox CreateCheckbox() => new HighContrastCheckbox();
    public ITextBox CreateTextBox() => new HighContrastTextBox();
}

public enum UIFamily {
    Light, Dark, HighContrast
}

public sealed class UIFactoryRegistry {
    private readonly Dictionary<UIFamily, Func<IUiThemeFactory>>_registrations = new();
    public void Register(UIFamily family, Func<IUiThemeFactory> factory) => _registrations[family] = factory;
    public IUiThemeFactory Create(UIFamily family) => _registrations.TryGetValue(family, out var factory) ? factory() : throw new InvalidOperationException($"No factory registered for {family}.");
}

public sealed class ThemedWindow {
    public void Render(IUiThemeFactory factory) {
        IButton button = factory.CreateButton();
        Console.WriteLine(button.Click());
        ICheckbox checkbox = factory.CreateCheckbox();
        Console.WriteLine(checkbox.Toggle());
        ITextBox textBox = factory.CreateTextBox();
        Console.WriteLine(textBox.EnterText());
    }
}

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
