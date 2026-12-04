using ATBooks.DesignPatterns.Creational.Prototype.Abstractions;
namespace ATBooks.DesignPatterns.Creational.Prototype.Models;

public sealed class EmailDraft : IPrototype<EmailDraft>
{
    public string Name { get; set; } = "Original";
    public List<string> CcRecipients { get; set; } = new();

    public EmailDraft Clone() => new()
    {
        Name = Name + " - Copy",
        CcRecipients = new List<string>(CcRecipients)
    };
}