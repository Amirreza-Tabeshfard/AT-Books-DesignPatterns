namespace ATBooks.DesignPatterns.Creational.Singleton.RefactoringGuru;
sealed class Singleton
{
    private Singleton() { }

    private static Singleton _instance;

    public static Singleton GetInstance()
    {
        _instance ??= new Singleton();
        
        return _instance;
    }

    public void someBusinessLogic()
    {
    }
}