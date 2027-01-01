public static class Program {
    public static void Main() {
        var hero = new GameCharacter {
            Name = "Hero"
        };
        var rival = new GameCharacter {
            Name = "Rival"
        };
        hero.Rival = rival;
        rival.Rival = hero;
        var copy = hero.Clone();
        Console.WriteLine($"Cycle preserved: {ReferenceEquals(copy,copy.Rival!.Rival)}");
        Console.WriteLine($"New graph: {!ReferenceEquals(hero,copy)}");
    }
}
