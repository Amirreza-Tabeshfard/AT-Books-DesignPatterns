public abstract class Logistics {
    protected abstract Transport CreateTransport();
    public string PlanDelivery(string value) => CreateTransport().Process(value);
}
