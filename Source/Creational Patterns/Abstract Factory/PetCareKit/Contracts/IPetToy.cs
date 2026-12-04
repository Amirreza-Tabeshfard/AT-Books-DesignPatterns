namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;

public interface IPetToy
{
    string DescribeWith(IPetFood relatedProduct);
}