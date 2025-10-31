namespace ConsoleApp26;

internal class EmailNotification :INotification
{
    public void Send(string message)
    {
        Console.WriteLine($"Email göndərildi: {message}");
    }
}
