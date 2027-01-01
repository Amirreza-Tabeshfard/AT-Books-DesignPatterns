public static class Program {
    public static void Main() {
        GameCharacter original = new();
        GameCharacter copy = original.Clone();
        copy.Name = "Clone Knight";
        copy.Stats.Health = 50;
        copy.Inventory.Add("Potion");
        Console.WriteLine($"Stats shared: {ReferenceEquals(original.Stats, copy.Stats)}");
        Console.WriteLine($"Inventory shared: {ReferenceEquals(original.Inventory, copy.Inventory)}");
        Console.WriteLine("Original health after clone mutation: " + original.Stats.Health);
    }
}
