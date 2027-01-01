public sealed class NotificationClient {
    public void Run(NotificationCreator creator, string value) {
        Console.WriteLine(creator.Notify(NotificationKind.First, value));
        Console.WriteLine(creator.Notify(NotificationKind.Second, value));
    }
}
