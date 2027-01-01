public sealed class Truck : ITransport {
    public string Deliver(string value) => $"{value} delivered by road.";
}
