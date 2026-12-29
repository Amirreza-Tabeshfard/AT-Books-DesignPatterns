public interface ITransport {
    string Process(string value);
}

public sealed class Truck : ITransport {
    public string Process(string value) => $"{value} delivered by road.";
}

public sealed class Ship : ITransport {
    public string Process(string value) => $"{value} delivered by sea.";
}

public enum TransportKind {
    First, Second
}

public sealed class Logistics {
    public ITransport CreateTransport(TransportKind kind) => kind switch {
        TransportKind.First => new Truck(), TransportKind.Second => new Ship(), _ => throw new ArgumentOutOfRangeException(nameof (kind))
    };
    public string PlanDelivery(TransportKind kind, string value) => CreateTransport(kind).Process(value);
}

public sealed class LogisticsApp {
    public void Run(Logistics creator, string value) {
        Console.WriteLine(creator.PlanDelivery(TransportKind.First, value));
        Console.WriteLine(creator.PlanDelivery(TransportKind.Second, value));
    }
}

public static class Program {
    public static void Main() => new LogisticsApp().Run(new Logistics(), "Books");
}
