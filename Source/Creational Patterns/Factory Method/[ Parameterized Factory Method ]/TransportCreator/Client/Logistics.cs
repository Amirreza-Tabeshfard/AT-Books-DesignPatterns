public sealed class Logistics {
    public ITransport CreateTransport(TransportKind kind) => kind switch {
        TransportKind.First => new Truck(), TransportKind.Second => new Ship(), _ => throw new ArgumentOutOfRangeException(nameof (kind))
    };
    public string PlanDelivery(TransportKind kind, string value) => CreateTransport(kind).Process(value);
}
