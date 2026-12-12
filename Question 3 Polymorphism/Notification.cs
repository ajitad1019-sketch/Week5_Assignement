namespace Q3_Polymorphism
{
    // Base class with a virtual method that child classes MAY override
    public class Notification
    {
        public virtual void Send(string message)
        {
            Console.WriteLine("Sending: " + message);
        }
    }
}