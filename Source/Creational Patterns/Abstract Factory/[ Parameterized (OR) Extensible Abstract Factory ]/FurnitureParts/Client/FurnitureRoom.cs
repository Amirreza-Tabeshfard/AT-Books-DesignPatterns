public sealed class FurnitureRoom {
    public void Render(IFurnitureFactory factory) {
        IChair chair = factory.CreateChair();
        Console.WriteLine(chair.SitOn());
        ISofa sofa = factory.CreateSofa();
        Console.WriteLine(sofa.RelaxOn());
        ICoffeeTable coffeeTable = factory.CreateCoffeeTable();
        Console.WriteLine(coffeeTable.PlaceCoffee());
    }
}
