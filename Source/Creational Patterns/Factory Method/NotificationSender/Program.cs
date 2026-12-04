using ATBooks.DesignPatterns.Creational.FactoryMethod.Creators;

NotificationCreator[] creators =
[
    new EmailNotificationCreator(),
    new SmsNotificationCreator()
];

foreach (var creator in creators)
    Console.WriteLine(creator.Run("Your order has been shipped."));