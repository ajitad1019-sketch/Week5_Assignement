namespace Q3_Polymorphism
{
    public class SmsNotification : Notification
    {
        public override void Send(string message)
        {
            Console.WriteLine("SMS sent: " + message);
        }
    }
}