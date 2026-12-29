public interface INotification {
    string Send(string value);
}

public sealed class EmailNotification : INotification {
    public string Send(string value) => $"{value} sent by email.";
}

public sealed class SmsNotification : INotification {
    public string Send(string value) => $"{value} sent by SMS.";
}

public abstract class NotificationCreator {
    protected abstract INotification CreateNotification();
    public string Notify(string value) {
        INotification product = CreateNotification();
        return product.Send(value);
    }
}

public sealed class EmailNotificationCreator : NotificationCreator {
    protected override INotification CreateNotification() => new EmailNotification();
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
        app.Run(new EmailNotificationCreator(), "Your order is ready");
        app.Run(new SmsNotificationCreator(), "Your order is ready");
    }
}
