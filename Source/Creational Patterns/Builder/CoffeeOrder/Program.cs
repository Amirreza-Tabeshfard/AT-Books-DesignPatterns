using ATBooks.DesignPatterns.Creational.Builder.Builders;

CoffeeOrderResult();

static void CoffeeOrderResult()
{
    var result = new CoffeeOrderBuilder().WithSize("Large").WithMilk("Oat milk").WithSugar(1).AddExtraShot().Build();
    Console.WriteLine(result);
}