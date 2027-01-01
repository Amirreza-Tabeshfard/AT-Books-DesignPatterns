public interface IComputerBuilder {
    void Reset();
    void WithCpu();
    void WithMemory();
    void WithStorage();
    void WithGraphics();
    Computer GetResult();
}
