namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;

public interface ICheckbox
{
    string DescribeWith(IButton relatedProduct);
}