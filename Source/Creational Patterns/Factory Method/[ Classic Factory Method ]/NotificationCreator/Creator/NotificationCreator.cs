public abstract class NotificationCreator {
    protected abstract INotification CreateNotification();
    public string Notify(string value) {
        INotification product = CreateNotification();
        return product.Send(value);
    }
}
