public interface IFamilyFactory<TFirst, TSecond, TThird> where TFirst : IChair where TSecond : ISofa where TThird : ICoffeeTable {
    TFirst CreateChair();
    TSecond CreateSofa();
    TThird CreateCoffeeTable();
}
