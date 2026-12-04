namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;

public interface IPetCareKitFactory
{
    IPetFood CreatePetFood();
    IPetToy CreatePetToy();
}