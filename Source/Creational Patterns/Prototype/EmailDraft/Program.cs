using ATBooks.DesignPatterns.Creational.Prototype.Models;

var original = new EmailDraft
{
    Name = "Base Template",
    CcRecipients = ["Item One", "Item Two"]
};

EmailDraft copy = original.Clone();
copy.CcRecipients.Add("manager@example.com");

Console.WriteLine($"Original: {original.Name} | {string.Join(", ", original.CcRecipients)}");
Console.WriteLine($"Copy: {copy.Name} | {string.Join(", ", copy.CcRecipients)}");