using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Products;

public sealed class Checkbox(string family) : ICheckbox
{
    public string DescribeWith(IButton relatedProduct) =>
        $"{family} Checkbox with {relatedProduct.Describe()}";
}