namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;

public interface IScanner
{
    string DescribeWith(IPrinter relatedProduct);
}