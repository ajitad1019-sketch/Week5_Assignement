namespace Q2_Inheritance
{
    // Manager inherits from Employee
    public class Manager : Employee
    {
        public int TeamSize { get; set; }

        public void HoldMeeting()
        {
            Console.WriteLine(Name + " is holding a meeting with a team of " + TeamSize + " members.");
        }
    }
}