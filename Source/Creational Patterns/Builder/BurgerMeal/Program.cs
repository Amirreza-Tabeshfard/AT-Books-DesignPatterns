using ATBooks.DesignPatterns.Creational.Builder.Builders;

BurgerMealResult();

static void BurgerMealResult()
{
    var result = new BurgerMealBuilder().WithBun("Whole-grain").WithPatty("Chicken").AddCheese().AddTopping("Mushrooms").AddTopping("Lettuce").WithSide("Salad").Build();
    Console.WriteLine(result);
}