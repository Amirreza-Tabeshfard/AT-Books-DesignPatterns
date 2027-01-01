public class NotificationCreator {
    protected virtual INotification CreateNotification() => new EmailNotification();
    public string Notify(string value) => CreateNotification().Process(value);
}
