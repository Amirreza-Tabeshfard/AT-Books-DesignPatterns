using ATBooks.DesignPatterns.Creational.Builder.Builders;

EmailMessageResult();

static void EmailMessageResult()
{
    var result = new EmailMessageBuilder().ToAddress("team@example.com").WithSubject("Weekly meeting").WithBody("The meeting will take place at 10:00 AM.").AddCc("manager@example.com").Build();
    Console.WriteLine(result);
}