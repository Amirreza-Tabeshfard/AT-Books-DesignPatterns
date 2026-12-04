namespace ATBooks.DesignPatterns.Creational.Singleton;

public sealed class PrintQueue
{
    private static readonly Lazy<PrintQueue> _instance = new(() => new PrintQueue());
    public static PrintQueue Instance => _instance.Value;

    private PrintQueue() { }

    private readonly Queue<string> _jobs = new();
    public int Count => _jobs.Count;
    public void Enqueue(string job) => _jobs.Enqueue(job);
    public string? PrintNext() => _jobs.Count == 0 ? null : _jobs.Dequeue();
}