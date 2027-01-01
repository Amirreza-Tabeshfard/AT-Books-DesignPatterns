public sealed class Ship : ITransport {
    public string Process(string value) => $"{value} delivered by sea.";
}
