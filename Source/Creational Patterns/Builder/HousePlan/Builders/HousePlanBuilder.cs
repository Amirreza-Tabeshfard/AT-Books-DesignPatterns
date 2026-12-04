using ATBooks.DesignPatterns.Creational.Builder.Models;
namespace ATBooks.DesignPatterns.Creational.Builder.Builders;

public sealed class HousePlanBuilder : IHousePlanBuilder
{
    private int _bedrooms = 2;
    private int _bathrooms = 1;
    private int _floors = 1;
    private bool _garage = false;
    private bool _garden = false;

    public IHousePlanBuilder WithBedrooms(int count)
    {
        _bedrooms = count;
        return this;
    }

    public IHousePlanBuilder WithBathrooms(int count)
    {
        _bathrooms = count;
        return this;
    }

    public IHousePlanBuilder WithFloors(int count)
    {
        _floors = count;
        return this;
    }

    public IHousePlanBuilder AddGarage()
    {
        _garage = true;
        return this;
    }

    public IHousePlanBuilder AddGarden()
    {
        _garden = true;
        return this;
    }

    public HousePlan Build() => new()
    {
            Bedrooms = _bedrooms,
            Bathrooms = _bathrooms,
            Floors = _floors,
            Garage = _garage,
            Garden = _garden
    };
}