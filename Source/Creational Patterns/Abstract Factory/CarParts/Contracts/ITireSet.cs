namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;

public interface ITireSet
{
    string DescribeWith(IEngine relatedProduct);
}