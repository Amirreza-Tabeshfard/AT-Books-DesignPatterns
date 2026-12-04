namespace ATBooks.DesignPatterns.Creational.AbstractFactory.RefactoringGuru;
public interface IAbstractProductB
{
    string UsefulFunctionB();

    string AnotherUsefulFunctionB(IAbstractProductA collaborator);
}