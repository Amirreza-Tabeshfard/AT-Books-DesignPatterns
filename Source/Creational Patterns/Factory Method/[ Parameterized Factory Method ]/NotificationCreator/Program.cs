public static class Program {
    public static void Main() => new NotificationClient().Run(new NotificationCreator(), "Your order is ready");
}
