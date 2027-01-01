public sealed class SmsNotificationCreator : NotificationCreator {
    protected override SmsNotification CreateNotification() => new SmsNotification();
}
