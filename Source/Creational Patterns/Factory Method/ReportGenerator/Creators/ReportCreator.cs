using ATBooks.DesignPatterns.Creational.FactoryMethod.Contracts;
namespace ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

public abstract class ReportCreator
{
    protected abstract IReportGenerator CreateProduct();

    public string Run(string period)
    {
        IReportGenerator product = CreateProduct();
        return product.Generate(period);
    }
}