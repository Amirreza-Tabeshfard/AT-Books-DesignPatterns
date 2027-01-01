public interface IFamilyFactory<TFirst, TSecond, TThird> where TFirst : IButton where TSecond : ICheckbox where TThird : ITextBox {
    TFirst CreateButton();
    TSecond CreateCheckbox();
    TThird CreateTextBox();
}
