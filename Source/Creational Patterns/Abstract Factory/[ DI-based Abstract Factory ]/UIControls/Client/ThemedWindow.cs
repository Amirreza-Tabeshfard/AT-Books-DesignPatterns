public sealed class ThemedWindow {
    private readonly IUiThemeFactory _factory;
    public ThemedWindow(IUiThemeFactory factory) => _factory = factory;
    public void Render() {
        IButton button = _factory.CreateButton();
        Console.WriteLine(button.Click());
        ICheckbox checkbox = _factory.CreateCheckbox();
        Console.WriteLine(checkbox.Toggle());
        ITextBox textBox = _factory.CreateTextBox();
        Console.WriteLine(textBox.EnterText());
    }
}
