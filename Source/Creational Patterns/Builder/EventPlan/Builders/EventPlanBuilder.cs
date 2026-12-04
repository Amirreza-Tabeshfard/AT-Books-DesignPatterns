using ATBooks.DesignPatterns.Creational.Builder.Models;
namespace ATBooks.DesignPatterns.Creational.Builder.Builders;

public sealed class EventPlanBuilder : IEventPlanBuilder
{
    private string _title = "New event";
    private string _venue = "Not specified";
    private int _guests = 10;
    private string _catering = "No catering";
    private bool _soundSystem = false;

    public IEventPlanBuilder WithTitle(string title)
    {
        _title = title;
        return this;
    }

    public IEventPlanBuilder AtVenue(string venue)
    {
        _venue = venue;
        return this;
    }

    public IEventPlanBuilder ForGuests(int guests)
    {
        _guests = guests;
        return this;
    }

    public IEventPlanBuilder WithCatering(string catering)
    {
        _catering = catering;
        return this;
    }

    public IEventPlanBuilder AddSoundSystem()
    {
        _soundSystem = true;
        return this;
    }

    public EventPlan Build() => new()
    {
            Title = _title,
            Venue = _venue,
            Guests = _guests,
            Catering = _catering,
            SoundSystem = _soundSystem
    };
}