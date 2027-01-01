public static class CompositionRoot {
    public static CarAssemblyLine CreateWindow() {
        ICarPartsFactory factory = new ElectricCarFactory();
        return new CarAssemblyLine(factory);
    }
}
