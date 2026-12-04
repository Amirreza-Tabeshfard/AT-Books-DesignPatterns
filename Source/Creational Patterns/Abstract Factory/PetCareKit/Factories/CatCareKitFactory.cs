using ATBooks.DesignPatterns.Creational.AbstractFactory.Contracts;
using ATBooks.DesignPatterns.Creational.AbstractFactory.Products;
namespace ATBooks.DesignPatterns.Creational.AbstractFactory.Factories;

public sealed class CatCareKitFactory : IPetCareKitFactory
{
    public IPetFood CreatePetFood() => new PetFood("Cat");
    public IPetToy CreatePetToy() => new PetToy("Cat");
}