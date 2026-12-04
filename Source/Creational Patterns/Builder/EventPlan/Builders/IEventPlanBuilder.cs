using ATBooks.DesignPatterns.Creational.Builder.Models;
namespace ATBooks.DesignPatterns.Creational.Builder.Builders;

public interface IEventPlanBuilder
{
    IEventPlanBuilder WithTitle(string title);
    IEventPlanBuilder AtVenue(string venue);
    IEventPlanBuilder ForGuests(int guests);
    IEventPlanBuilder WithCatering(string catering);
    IEventPlanBuilder AddSoundSystem();
    EventPlan Build();
}