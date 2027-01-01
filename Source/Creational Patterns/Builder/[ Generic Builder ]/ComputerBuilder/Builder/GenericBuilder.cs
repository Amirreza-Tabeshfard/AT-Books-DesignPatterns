public sealed class GenericBuilder<TProduct> {
    private readonly Func<TProduct> _factory;
    private readonly List<Action<TProduct>>_steps = new();
    public GenericBuilder(Func<TProduct> factory) => _factory = factory;
    public GenericBuilder<TProduct> AddStep(Action<TProduct> step) {
        _steps.Add(step);
        return this;
    }
    public TProduct Build() {
        TProduct item = _factory();
        foreach (Action<TProduct> step in _steps) step(item);
        return item;
    }
}
