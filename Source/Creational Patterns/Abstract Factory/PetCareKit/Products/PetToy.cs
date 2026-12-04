using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Products;

public sealed class PetToy(string family) : IPetToy
{
    public string DescribeWith(IPetFood relatedProduct) =>
        $"{family} PetToy with {relatedProduct.Describe()}";
}