public abstract class Transport {
    public abstract string Process(string value);
}

public sealed class Truck : Transport {
    public override string Process(string value) => $"{value} delivered by road.";
}

public sealed class Ship : Transport {
    public override string Process(string value) => $"{value} delivered by sea.";
}

public abstract class Logistics {
    protected abstract Transport CreateTransport();
    public string PlanDelivery(string value) => CreateTransport().Process(value);
}

public sealed class RoadLogistics : Logistics {
    protected override Truck CreateTransport() => new Truck();
}

public sealed class SeaLogistics : Logistics {
    protected override Ship CreateTransport() => new Ship();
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
