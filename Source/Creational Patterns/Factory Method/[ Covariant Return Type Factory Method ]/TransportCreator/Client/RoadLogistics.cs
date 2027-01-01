public sealed class RoadLogistics : Logistics {
    protected override Truck CreateTransport() => new Truck();
}
