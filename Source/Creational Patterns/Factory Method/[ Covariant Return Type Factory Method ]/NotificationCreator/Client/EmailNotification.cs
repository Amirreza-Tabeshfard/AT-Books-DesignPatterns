public sealed class EmailNotification : Notification {
    public override string Process(string value) => $"{value} sent by email.";
}
