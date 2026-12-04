namespace ATBooks.DesignPatterns.Creational.FactoryMethod.RefactoringGuru;
class ConcreteCreator1 : Creator
{
    public override IProduct FactoryMethod()
    {
        return new ConcreteProduct1();
    }
}