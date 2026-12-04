namespace ATBooks.DesignPatterns.Creational.Builder.Models;

public sealed class EventPlan
{
    public string Title { get; init; } = "New event";
    public string Venue { get; init; } = "Not specified";
    public int Guests { get; init; } = 10;
    public string Catering { get; init; } = "No catering";
    public bool SoundSystem { get; init; } = false;

    public override string ToString()
    {
        return $"{Title} at {Venue} for {Guests} guests; Catering: {Catering}; Sound system: {SoundSystem}";
    }
}