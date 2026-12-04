using ATBooks.DesignPatterns.Creational.Singleton;

StoreInventory.Instance.AddStock("Book", 2);
Console.WriteLine($"Book stock: {StoreInventory.Instance.GetStock("Book")}");