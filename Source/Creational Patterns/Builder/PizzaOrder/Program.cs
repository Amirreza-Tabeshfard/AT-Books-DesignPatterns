using ATBooks.DesignPatterns.Creational.Builder.Builders;

PizzaOrderResult();

static void PizzaOrderResult()
{
    var result = new PizzaOrderBuilder().WithSize("Large").WithCrust("Thin").AddTopping("Mushrooms").AddTopping("Olives").AddExtraCheese().Build();
    Console.WriteLine(result);
}