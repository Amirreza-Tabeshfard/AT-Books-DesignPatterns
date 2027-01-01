public sealed class EmailNotification : INotification {
    public string Process(string value) => $"{value} sent by email.";
}
