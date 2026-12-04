namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;

public interface IAccommodation
{
    string DescribeWith(ITransport relatedProduct);
}