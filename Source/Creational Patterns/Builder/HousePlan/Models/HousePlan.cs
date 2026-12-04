namespace ATBooks.DesignPatterns.Creational.Builder.Models;

public sealed class HousePlan
{
    public int Bedrooms { get; init; } = 2;
    public int Bathrooms { get; init; } = 1;
    public int Floors { get; init; } = 1;
    public bool Garage { get; init; } = false;
    public bool Garden { get; init; } = false;

    public override string ToString()
    {
        return $"House plan: {Bedrooms} bedrooms, {Bathrooms} bathrooms, {Floors} floors, Garage: {Garage}, Garden: {Garden}";
    }
}