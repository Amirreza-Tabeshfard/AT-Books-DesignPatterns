using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Products;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

public sealed class DogCareKitFactory : IPetCareKitFactory
{
    public IPetFood CreatePetFood() => new PetFood("Dog");
    public IPetToy CreatePetToy() => new PetToy("Dog");
}