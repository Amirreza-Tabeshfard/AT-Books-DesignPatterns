using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Products;

public sealed class Cable(string family) : ICable
{
    public string DescribeWith(ICharger relatedProduct) =>
        $"{family} Cable with {relatedProduct.Describe()}";
}