public interface IMessageSender
{
    void Send(string message);
}

public class EmailSender : IMessageSender
{
    public void Send(string message) => Console.WriteLine($"Sexy Email: {message}");
}

public class NotificationService
{
    private readonly IMessageSender _sender;
    public NotificationService(IMessageSender sender) => _sender = sender;

    public void Notify(string msg) => _sender.Send(msg);
}

class Program
{
    static void Main()
    {
        IMessageSender sender = new EmailSender();
        var notificationService = new NotificationService(sender);
        notificationService.Notify("Your order has been shipped.aa");
    }
}