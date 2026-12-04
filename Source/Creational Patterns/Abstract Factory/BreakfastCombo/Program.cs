using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

IBreakfastFactory[] factories =
[
    new TraditionalBreakfastFactory(),
    new HealthyBreakfastFactory()
];

foreach (IBreakfastFactory factory in factories)
{
    IHotDrink firstProduct = factory.CreateHotDrink();
    IBreakfastMeal secondProduct = factory.CreateBreakfastMeal();

    Console.WriteLine(secondProduct.DescribeWith(firstProduct));
}