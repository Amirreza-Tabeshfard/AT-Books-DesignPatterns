public sealed class EmailNotificationCreator : NotificationCreator {
    protected override EmailNotification CreateNotification() => new EmailNotification();
}
