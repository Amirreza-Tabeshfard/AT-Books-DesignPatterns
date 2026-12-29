public interface ITransport {
    string Process(string value);
}

public sealed class Truck : ITransport {
    public string Process(string value) => $"{value} delivered by road.";
}

public sealed class Ship : ITransport {
    public string Process(string value) => $"{value} delivered by sea.";
}

public class Logistics {
    protected virtual ITransport CreateTransport() => new Truck();
    public string PlanDelivery(string value) => CreateTransport().Process(value);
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
        app.Run(new Logistics(), "Books (default Creator)");
        app.Run(new SeaLogistics(), "Books (overridden Creator)");
    }
}
