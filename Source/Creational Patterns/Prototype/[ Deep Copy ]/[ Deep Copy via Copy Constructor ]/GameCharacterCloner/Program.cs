public static class Program {
    public static void Main() {
        GameCharacter original = new();
        GameCharacter copy = original.Clone();
        copy.Stats.Health = 25;
        copy.Inventory.Add("Potion");
        Console.WriteLine($"Independent nested state: {!ReferenceEquals(original.Stats,copy.Stats) && !ReferenceEquals(original.Inventory,copy.Inventory)}");
        Console.WriteLine("Original health: " + original.Stats.Health);
    }
}
