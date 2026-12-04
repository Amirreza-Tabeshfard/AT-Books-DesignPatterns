namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;

public interface IHeadset
{
    string DescribeWith(IController relatedProduct);
}