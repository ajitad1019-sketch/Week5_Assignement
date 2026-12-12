namespace Q4_Interface
{
    public class EsewaPayment : IPayment
    {
        public void Pay(double amount)
        {
            Console.WriteLine("Paid Rs. " + amount + " using eSewa");
        }
    }
}