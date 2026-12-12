namespace Q2_Inheritance
{
    // Base class
    public class Employee
    {
        public string Name { get; set; } = "";
        public double Salary { get; set; }

        public void ShowDetails()
        {
            Console.WriteLine("Name   : " + Name);
            Console.WriteLine("Salary : Rs. " + Salary);
        }
    }
}