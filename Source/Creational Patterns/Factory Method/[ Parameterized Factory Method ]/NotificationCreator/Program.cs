public interface INotification {
    string Process(string value);
}

public sealed class EmailNotification : INotification {
    public string Process(string value) => $"{value} sent by email.";
}

public sealed class SmsNotification : INotification {
    public string Process(string value) => $"{value} sent by SMS.";
}

public enum NotificationKind {
    First, Second
}

public sealed class NotificationCreator {
    public INotification CreateNotification(NotificationKind kind) => kind switch {
        NotificationKind.First => new EmailNotification(), NotificationKind.Second => new SmsNotification(), _ => throw new ArgumentOutOfRangeException(nameof (kind))
    };
    public string Notify(NotificationKind kind, string value) => CreateNotification(kind).Process(value);
}

public sealed class NotificationClient {
    public void Run(NotificationCreator creator, string value) {
        Console.WriteLine(creator.Notify(NotificationKind.First, value));
        Console.WriteLine(creator.Notify(NotificationKind.Second, value));
    }
}

public static class Program {
    public static void Main() => new NotificationClient().Run(new NotificationCreator(), "Your order is ready");
}
