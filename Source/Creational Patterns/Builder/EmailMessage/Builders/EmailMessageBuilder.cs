using ATBooks.DesignPatterns.Creational.Builder.Models;
namespace ATBooks.DesignPatterns.Creational.Builder.Builders;

public sealed class EmailMessageBuilder : IEmailMessageBuilder
{
    private string _to = "";
    private string _subject = "No subject";
    private string _body = "";
    private List<string> _cc = new();

    public IEmailMessageBuilder ToAddress(string address)
    {
        _to = address;
        return this;
    }

    public IEmailMessageBuilder WithSubject(string subject)
    {
        _subject = subject;
        return this;
    }

    public IEmailMessageBuilder WithBody(string body)
    {
        _body = body;
        return this;
    }

    public IEmailMessageBuilder AddCc(string address)
    {
        _cc.Add(address);
        return this;
    }

    public EmailMessage Build() => new()
    {
            To = _to,
            Subject = _subject,
            Body = _body,
            Cc = new(_cc)
    };
}