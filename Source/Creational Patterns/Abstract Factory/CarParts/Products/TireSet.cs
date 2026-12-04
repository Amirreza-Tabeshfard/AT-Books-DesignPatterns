using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Products;

public sealed class TireSet(string family) : ITireSet
{
    public string DescribeWith(IEngine relatedProduct) =>
        $"{family} TireSet with {relatedProduct.Describe()}";
}