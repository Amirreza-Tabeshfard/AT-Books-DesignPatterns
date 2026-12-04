using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Products;

public sealed class Headset(string family) : IHeadset
{
    public string DescribeWith(IController relatedProduct) =>
        $"{family} Headset with {relatedProduct.Describe()}";
}