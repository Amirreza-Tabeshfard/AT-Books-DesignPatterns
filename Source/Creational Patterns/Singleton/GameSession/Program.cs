using ATBooks.DesignPatterns.Creational.Singleton;

GameSession.Instance.AddScore(150);
GameSession.Instance.AdvanceLevel();
Console.WriteLine($"Level: {GameSession.Instance.Level}, Score: {GameSession.Instance.Score}");