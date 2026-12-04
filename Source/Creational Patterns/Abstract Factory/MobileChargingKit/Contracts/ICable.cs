namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;

public interface ICable
{
    string DescribeWith(ICharger relatedProduct);
}