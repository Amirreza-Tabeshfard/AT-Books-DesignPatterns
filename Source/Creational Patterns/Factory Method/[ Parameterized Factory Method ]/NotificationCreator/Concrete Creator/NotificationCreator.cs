public sealed class NotificationCreator {
    public INotification CreateNotification(NotificationKind kind) => kind switch {
        NotificationKind.First => new EmailNotification(), NotificationKind.Second => new SmsNotification(), _ => throw new ArgumentOutOfRangeException(nameof (kind))
    };
    public string Notify(NotificationKind kind, string value) => CreateNotification(kind).Process(value);
}
