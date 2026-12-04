using ATBooks.DesignPatterns.Creational.Singleton;

MemoryCache.Instance.Set("welcome", "Welcome");
Console.WriteLine(MemoryCache.Instance.Get("welcome"));
Console.WriteLine(ReferenceEquals(MemoryCache.Instance, MemoryCache.Instance));