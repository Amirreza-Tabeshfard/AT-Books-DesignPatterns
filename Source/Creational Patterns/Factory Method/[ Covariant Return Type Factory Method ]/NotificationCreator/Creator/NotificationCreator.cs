public abstract class NotificationCreator {
    protected abstract Notification CreateNotification();
    public string Notify(string value) => CreateNotification().Process(value);
}
