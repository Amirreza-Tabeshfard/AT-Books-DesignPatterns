public interface INotification {
    string Process(string value);
}

public sealed class EmailNotification : INotification {
    public string Process(string value) => $"{value} sent by email.";
}

public sealed class SmsNotification : INotification {
    public string Process(string value) => $"{value} sent by SMS.";
}

public class NotificationCreator {
    protected virtual INotification CreateNotification() => new EmailNotification();
    public string Notify(string value) => CreateNotification().Process(value);
}

public sealed class SmsNotificationCreator : NotificationCreator {
    protected override INotification CreateNotification() => new SmsNotification();
}

public sealed class NotificationClient {
    public void Run(NotificationCreator creator, string value) => Console.WriteLine(creator.Notify(value));
}

public static class Program {
    public static void Main() {
        var app = new NotificationClient();
        app.Run(new NotificationCreator(), "Your order is ready (default Creator)");
        app.Run(new SmsNotificationCreator(), "Your order is ready (overridden Creator)");
    }
}
