public interface IPrototype<T> {
    T Clone(Dictionary<object, object> visited);
}
