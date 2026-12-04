namespace ATBooks.DesignPatterns.Creational.Singleton;

public sealed class GameSession
{
    private static readonly Lazy<GameSession> _instance = new(() => new GameSession());
    public static GameSession Instance => _instance.Value;

    private GameSession() { }

    public int Score { get; private set; }
    public int Level { get; private set; } = 1;
    public void AddScore(int points) => Score += points;
    public void AdvanceLevel() => Level++;

}