using ATBooks.DesignPatterns.Creational.Singleton;

NotificationCenter.Instance.Publish("Order placed");
NotificationCenter.Instance.Publish("Payment confirmed");
Console.WriteLine(string.Join(" | ", NotificationCenter.Instance.Messages));