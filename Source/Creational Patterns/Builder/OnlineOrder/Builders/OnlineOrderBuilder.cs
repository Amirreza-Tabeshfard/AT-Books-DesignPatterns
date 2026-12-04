using ATBooks.DesignPatterns.Creational.Builder.Models;
namespace ATBooks.DesignPatterns.Creational.Builder.Builders;

public sealed class OnlineOrderBuilder : IOnlineOrderBuilder
{
    private string _customer = "Guest";
    private string _address = "Not provided";
    private List<string> _items = new();
    private bool _giftWrap = false;

    public IOnlineOrderBuilder ForCustomer(string customer)
    {
        _customer = customer;
        return this;
    }

    public IOnlineOrderBuilder DeliverTo(string address)
    {
        _address = address;
        return this;
    }

    public IOnlineOrderBuilder AddItem(string item)
    {
        _items.Add(item);
        return this;
    }

    public IOnlineOrderBuilder WrapAsGift()
    {
        _giftWrap = true;
        return this;
    }

    public OnlineOrder Build() => new()
    {
            Customer = _customer,
            Address = _address,
            Items = new(_items),
            GiftWrap = _giftWrap
    };
}