using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Products;

public sealed class Accommodation(string family) : IAccommodation
{
    public string DescribeWith(ITransport relatedProduct) =>
        $"{family} Accommodation with {relatedProduct.Describe()}";
}