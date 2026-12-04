using ATBooks.DesignPatterns.Creational.Builder.Builders;

HousePlanResult();

static void HousePlanResult()
{
    var result = new HousePlanBuilder().WithBedrooms(3).WithBathrooms(2).WithFloors(2).AddGarage().AddGarden().Build();
    Console.WriteLine(result);
}