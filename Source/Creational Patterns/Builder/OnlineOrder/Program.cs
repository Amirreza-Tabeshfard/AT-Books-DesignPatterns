using ATBooks.DesignPatterns.Creational.Builder.Builders;

OnlineOrderResult();

static void OnlineOrderResult()
{
    var result = new OnlineOrderBuilder().ForCustomer("Sarah").DeliverTo("123 Main Street").AddItem("Book").AddItem("Notebook").WrapAsGift().Build();
    Console.WriteLine(result);
}