namespace ATBooks.DesignPatterns.Creational.Singleton;

public sealed class NotificationCenter
{
    private static readonly Lazy<NotificationCenter> _instance = new(() => new NotificationCenter());
    public static NotificationCenter Instance => _instance.Value;

    private NotificationCenter() { }

    private readonly List<string> _messages = new();
    public IReadOnlyList<string> Messages => _messages;
    public void Publish(string message) => _messages.Add(message);

}