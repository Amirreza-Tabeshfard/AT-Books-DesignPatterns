using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Products;

public sealed class Sofa(string family) : ISofa
{
    public string DescribeWith(IChair relatedProduct) =>
        $"{family} Sofa with {relatedProduct.Describe()}";
}