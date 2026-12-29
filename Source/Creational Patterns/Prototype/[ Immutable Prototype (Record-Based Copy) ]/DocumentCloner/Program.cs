public interface IPrototype<T> {
    T CreateCopy();
}

public sealed record DocumentMetadata(string Author, string Version);
public sealed record Document(string Title, DocumentMetadata Metadata, string Category) : IPrototype<Document> {
    public Document CreateCopy() => this with {
        Metadata = Metadata with {
        }
    };
}

public static class Program {
    public static void Main() {
        Document original = new("Creational Patterns", new("A. Reader", "1.0"), "Education");
        Document copy = original.CreateCopy() with {
            Title = "Copied Guide"
        };
        Console.WriteLine(original.Title + " -> " + copy.Title);
        Console.WriteLine($"Distinct instances: {!ReferenceEquals(original, copy)}");
    }
}
