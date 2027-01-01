public sealed class Ship : Transport {
    public override string Process(string value) => $"{value} delivered by sea.";
}
