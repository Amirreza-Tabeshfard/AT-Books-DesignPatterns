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
