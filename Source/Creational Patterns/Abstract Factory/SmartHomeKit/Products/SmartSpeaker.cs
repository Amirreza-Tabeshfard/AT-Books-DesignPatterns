using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Products;

public sealed class SmartSpeaker(string family) : ISmartSpeaker
{
    public string DescribeWith(ISmartLight relatedProduct) =>
        $"{family} SmartSpeaker with {relatedProduct.Describe()}";
}