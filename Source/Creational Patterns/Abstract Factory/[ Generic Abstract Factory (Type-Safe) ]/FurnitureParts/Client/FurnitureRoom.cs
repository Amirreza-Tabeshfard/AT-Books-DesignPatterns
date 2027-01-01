public sealed class FurnitureRoom {
    public void Render<TFirst, TSecond, TThird>(IFamilyFactory<TFirst, TSecond, TThird> factory) where TFirst : IChair where TSecond : ISofa where TThird : ICoffeeTable {
        IChair chair = factory.CreateChair();
        Console.WriteLine(chair.SitOn());
        ISofa sofa = factory.CreateSofa();
        Console.WriteLine(sofa.RelaxOn());
        ICoffeeTable coffeeTable = factory.CreateCoffeeTable();
        Console.WriteLine(coffeeTable.PlaceCoffee());
    }
}
