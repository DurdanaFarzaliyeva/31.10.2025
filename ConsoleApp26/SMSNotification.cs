namespace ConsoleApp26;

internal class SMSNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine($"SMS göndərildi: {message}");
    }
}
