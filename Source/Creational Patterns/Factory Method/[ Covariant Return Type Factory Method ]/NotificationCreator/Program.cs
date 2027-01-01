public static class Program {
    public static void Main() {
        var app = new NotificationClient();
        app.Run(new EmailNotificationCreator(), "Your order is ready");
        app.Run(new SmsNotificationCreator(), "Your order is ready");
    }
}
