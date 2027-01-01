public sealed class DocumentPublishingApp {
    public void Run(DocumentCreator creator, string value) {
        Console.WriteLine(creator.Publish(DocumentKind.First, value));
        Console.WriteLine(creator.Publish(DocumentKind.Second, value));
    }
}
