using ATBooks.DesignPatterns.Creational.Builder.Models;
namespace ATBooks.DesignPatterns.Creational.Builder.Builders;

public interface IEmailMessageBuilder
{
    IEmailMessageBuilder ToAddress(string address);
    IEmailMessageBuilder WithSubject(string subject);
    IEmailMessageBuilder WithBody(string body);
    IEmailMessageBuilder AddCc(string address);
    EmailMessage Build();
}