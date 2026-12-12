namespace Q3_Polymorphism
{
    public class EmailNotification : Notification
    {
        public override void Send(string message)
        {
            Console.WriteLine("Email sent: " + message);
        }
    }
}