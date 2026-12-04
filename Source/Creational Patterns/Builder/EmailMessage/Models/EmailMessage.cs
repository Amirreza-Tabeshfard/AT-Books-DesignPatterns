namespace ATBooks.DesignPatterns.Creational.Builder.Models;

public sealed class EmailMessage
{
    public string To { get; init; } = "";
    public string Subject { get; init; } = "No subject";
    public string Body { get; init; } = "";
    public List<string> Cc { get; init; } = new();

    public override string ToString()
    {
        return $"Email to {To}; Subject: {Subject}; CC: {string.Join(", ", Cc)}; Body: {Body}";
    }
}