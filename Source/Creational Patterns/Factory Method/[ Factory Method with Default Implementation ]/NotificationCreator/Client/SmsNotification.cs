public sealed class SmsNotification : INotification {
    public string Process(string value) => $"{value} sent by SMS.";
}
