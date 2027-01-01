public sealed class Shape : IPrototype<Shape> {
    private static readonly global::System.Text.Json.JsonSerializerOptions Options = new() {
        ReferenceHandler = global::System.Text.Json.Serialization.ReferenceHandler.Preserve
    };
    public int X {
        get;
        set;
    } = 10;
    public int Y {
        get;
        set;
    } = 20;
    public string Kind {
        get;
        set;
    } = "Circle";
    public string Color {
        get;
        set;
    } = "Blue";
    public int Size {
        get;
        set;
    } = 5;
    public Shape Clone() {
        string json = global::System.Text.Json.JsonSerializer.Serialize(this, Options);
        return global::System.Text.Json.JsonSerializer.Deserialize<Shape>(json, Options)!;
    }
}
