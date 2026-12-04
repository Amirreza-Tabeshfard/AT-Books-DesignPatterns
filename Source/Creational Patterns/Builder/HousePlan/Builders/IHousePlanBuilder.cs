using ATBooks.DesignPatterns.Creational.Builder.Models;
namespace ATBooks.DesignPatterns.Creational.Builder.Builders;

public interface IHousePlanBuilder
{
    IHousePlanBuilder WithBedrooms(int count);
    IHousePlanBuilder WithBathrooms(int count);
    IHousePlanBuilder WithFloors(int count);
    IHousePlanBuilder AddGarage();
    IHousePlanBuilder AddGarden();
    HousePlan Build();
}