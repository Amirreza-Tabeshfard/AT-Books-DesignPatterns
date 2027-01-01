public sealed class Ship : ITransport {
    public string Deliver(string value) => $"{value} delivered by sea.";
}
