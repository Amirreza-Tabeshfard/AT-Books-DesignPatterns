public sealed class EmailNotification : INotification {
    public string Send(string value) => $"{value} sent by email.";
}
