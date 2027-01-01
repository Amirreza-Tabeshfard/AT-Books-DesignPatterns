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
