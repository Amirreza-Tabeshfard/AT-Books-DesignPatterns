public static class Program {
    public static void Main() {
        GameCharacter original = new();
        GameCharacter copy = original.Clone();
        copy.Inventory.Add("Potion");
        copy.Stats.Health = 40;
        Console.WriteLine($"Deep copy: {!ReferenceEquals(original.Stats,copy.Stats) && !ReferenceEquals(original.Inventory,copy.Inventory)}");
        Console.WriteLine("Original health: " + original.Stats.Health);
    }
}
