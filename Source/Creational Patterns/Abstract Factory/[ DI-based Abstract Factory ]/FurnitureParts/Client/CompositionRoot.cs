public static class CompositionRoot {
    public static FurnitureRoom CreateWindow() {
        IFurnitureFactory factory = new ModernFurnitureFactory();
        return new FurnitureRoom(factory);
    }
}
