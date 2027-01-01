public class Logistics {
    protected virtual ITransport CreateTransport() => new Truck();
    public string PlanDelivery(string value) => CreateTransport().Process(value);
}
