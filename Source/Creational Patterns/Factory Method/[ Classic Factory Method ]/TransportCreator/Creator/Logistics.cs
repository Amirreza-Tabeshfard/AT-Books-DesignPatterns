public abstract class Logistics {
    protected abstract ITransport CreateTransport();
    public string PlanDelivery(string value) {
        ITransport product = CreateTransport();
        return product.Deliver(value);
    }
}
