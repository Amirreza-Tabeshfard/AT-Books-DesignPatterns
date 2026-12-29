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

public interface IFamilyFactory<TFirst, TSecond, TThird> where TFirst : IButton where TSecond : ICheckbox where TThird : ITextBox {
    TFirst CreateButton();
    TSecond CreateCheckbox();
    TThird CreateTextBox();
}

public sealed class LightUIFactory : IFamilyFactory<LightButton, LightCheckbox, LightTextBox> {
    public LightButton CreateButton() => new();
    public LightCheckbox CreateCheckbox() => new();
    public LightTextBox CreateTextBox() => new();
}

public sealed class DarkUIFactory : IFamilyFactory<DarkButton, DarkCheckbox, DarkTextBox> {
    public DarkButton CreateButton() => new();
    public DarkCheckbox CreateCheckbox() => new();
    public DarkTextBox CreateTextBox() => new();
}

public sealed class HighContrastUIFactory : IFamilyFactory<HighContrastButton, HighContrastCheckbox, HighContrastTextBox> {
    public HighContrastButton CreateButton() => new();
    public HighContrastCheckbox CreateCheckbox() => new();
    public HighContrastTextBox CreateTextBox() => new();
}

public sealed class ThemedWindow {
    public void Render<TFirst, TSecond, TThird>(IFamilyFactory<TFirst, TSecond, TThird> factory) where TFirst : IButton where TSecond : ICheckbox where TThird : ITextBox {
        IButton button = factory.CreateButton();
        Console.WriteLine(button.Click());
        ICheckbox checkbox = factory.CreateCheckbox();
        Console.WriteLine(checkbox.Toggle());
        ITextBox textBox = factory.CreateTextBox();
        Console.WriteLine(textBox.EnterText());
    }
}

public static class Program {
    public static void Main() => new ThemedWindow().Render(new LightUIFactory());
}
