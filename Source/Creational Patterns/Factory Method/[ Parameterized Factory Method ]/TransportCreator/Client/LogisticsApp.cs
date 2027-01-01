public sealed class LogisticsApp {
    public void Run(Logistics creator, string value) {
        Console.WriteLine(creator.PlanDelivery(TransportKind.First, value));
        Console.WriteLine(creator.PlanDelivery(TransportKind.Second, value));
    }
}
