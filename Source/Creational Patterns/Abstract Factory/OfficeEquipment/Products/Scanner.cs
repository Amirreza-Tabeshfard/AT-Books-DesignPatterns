using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Products;

public sealed class Scanner(string family) : IScanner
{
    public string DescribeWith(IPrinter relatedProduct) =>
        $"{family} Scanner with {relatedProduct.Describe()}";
}