using ATBooks.DesignPatterns.Creational.Builder.Models;
namespace ATBooks.DesignPatterns.Creational.Builder.Builders;

public interface IOnlineOrderBuilder
{
    IOnlineOrderBuilder ForCustomer(string customer);
    IOnlineOrderBuilder DeliverTo(string address);
    IOnlineOrderBuilder AddItem(string item);
    IOnlineOrderBuilder WrapAsGift();
    OnlineOrder Build();
}