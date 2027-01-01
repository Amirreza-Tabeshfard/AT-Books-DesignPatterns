public sealed class Truck : ITransport {
    public string Process(string value) => $"{value} delivered by road.";
}
