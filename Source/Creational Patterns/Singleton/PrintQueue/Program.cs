using ATBooks.DesignPatterns.Creational.Singleton;

PrintQueue.Instance.Enqueue("monthly-report.pdf");
PrintQueue.Instance.Enqueue("invoice-123.pdf");
Console.WriteLine($"Print queue: {PrintQueue.Instance.Count} jobs");
Console.WriteLine($"Printed: {PrintQueue.Instance.PrintNext()}");