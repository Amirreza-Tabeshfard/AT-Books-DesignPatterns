public sealed class SmsNotification : INotification {
    public string Send(string value) => $"{value} sent by SMS.";
}
