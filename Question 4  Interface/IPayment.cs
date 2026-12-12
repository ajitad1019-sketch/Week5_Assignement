namespace Q4_Interface
{
    // An interface only declares WHAT must be done, not HOW
    public interface IPayment
    {
        void Pay(double amount);
    }
}