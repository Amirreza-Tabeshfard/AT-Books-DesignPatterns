public sealed class FurnitureRoom {
    private readonly IFurnitureFactory _factory;
    public FurnitureRoom(IFurnitureFactory factory) => _factory = factory;
    public void Render() {
        IChair chair = _factory.CreateChair();
        Console.WriteLine(chair.SitOn());
        ISofa sofa = _factory.CreateSofa();
        Console.WriteLine(sofa.RelaxOn());
        ICoffeeTable coffeeTable = _factory.CreateCoffeeTable();
        Console.WriteLine(coffeeTable.PlaceCoffee());
    }
}
