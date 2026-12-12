namespace Q4_Interface
{
    public class CashPayment : IPayment
    {
        public void Pay(double amount)
        {
            Console.WriteLine("Paid Rs. " + amount + " in cash");
        }
    }
}