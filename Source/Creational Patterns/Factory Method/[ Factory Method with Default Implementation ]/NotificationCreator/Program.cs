public static class Program {
    public static void Main() {
        var app = new NotificationClient();
        app.Run(new NotificationCreator(), "Your order is ready (default Creator)");
        app.Run(new SmsNotificationCreator(), "Your order is ready (overridden Creator)");
    }
}
