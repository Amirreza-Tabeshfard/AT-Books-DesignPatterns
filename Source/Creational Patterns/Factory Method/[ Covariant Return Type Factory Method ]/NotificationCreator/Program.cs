public abstract class Notification {
    public abstract string Process(string value);
}

public sealed class EmailNotification : Notification {
    public override string Process(string value) => $"{value} sent by email.";
}

public sealed class SmsNotification : Notification {
    public override string Process(string value) => $"{value} sent by SMS.";
}

public abstract class NotificationCreator {
    protected abstract Notification CreateNotification();
    public string Notify(string value) => CreateNotification().Process(value);
}

public sealed class EmailNotificationCreator : NotificationCreator {
    protected override EmailNotification CreateNotification() => new EmailNotification();
}

public sealed class SmsNotificationCreator : NotificationCreator {
    protected override SmsNotification CreateNotification() => new SmsNotification();
}

public sealed class NotificationClient {
    public void Run(NotificationCreator creator, string value) => Console.WriteLine(creator.Notify(value));
}

public static class Program {
    public static void Main() {
        var app = new NotificationClient();
        app.Run(new EmailNotificationCreator(), "Your order is ready");
        app.Run(new SmsNotificationCreator(), "Your order is ready");
    }
}
