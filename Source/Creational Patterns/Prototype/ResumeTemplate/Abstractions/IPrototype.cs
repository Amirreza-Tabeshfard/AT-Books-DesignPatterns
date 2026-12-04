namespace ATBooks.DesignPatterns.Creational.Prototype.Abstractions;

public interface IPrototype<out T>
{
    T Clone();
}