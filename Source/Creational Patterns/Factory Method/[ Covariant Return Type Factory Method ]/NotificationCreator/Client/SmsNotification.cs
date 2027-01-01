public sealed class SmsNotification : Notification {
    public override string Process(string value) => $"{value} sent by SMS.";
}
