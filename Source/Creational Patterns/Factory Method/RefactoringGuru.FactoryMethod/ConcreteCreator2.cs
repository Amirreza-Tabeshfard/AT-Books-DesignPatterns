namespace ATBooks.DesignPatterns.Creational.FactoryMethod.RefactoringGuru;
class ConcreteCreator2 : Creator
{
    public override IProduct FactoryMethod()
    {
        return new ConcreteProduct2();
    }
}