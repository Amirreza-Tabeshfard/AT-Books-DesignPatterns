public interface ITransport {
    string Deliver(string value);
}

public sealed class Truck : ITransport {
    public string Deliver(string value) => $"{value} delivered by road.";
}

public sealed class Ship : ITransport {
    public string Deliver(string value) => $"{value} delivered by sea.";
}

public abstract class Logistics {
    protected abstract ITransport CreateTransport();
    public string PlanDelivery(string value) {
        ITransport product = CreateTransport();
        return product.Deliver(value);
    }
}

public sealed class RoadLogistics : Logistics {
    protected override ITransport CreateTransport() => new Truck();
}

public sealed class SeaLogistics : Logistics {
    protected override ITransport CreateTransport() => new Ship();
}

public sealed class LogisticsApp {
    public void Run(Logistics creator, string value) => Console.WriteLine(creator.PlanDelivery(value));
}

public static class Program {
    public static void Main() {
        var app = new LogisticsApp();
        app.Run(new RoadLogistics(), "Books");
        app.Run(new SeaLogistics(), "Books");
    }
}
