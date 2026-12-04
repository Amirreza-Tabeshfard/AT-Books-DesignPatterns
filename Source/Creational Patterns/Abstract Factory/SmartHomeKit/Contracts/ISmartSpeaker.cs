namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;

public interface ISmartSpeaker
{
    string DescribeWith(ISmartLight relatedProduct);
}