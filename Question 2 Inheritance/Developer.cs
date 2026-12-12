namespace Q2_Inheritance
{
    // Developer inherits from Employee
    public class Developer : Employee
    {
        public string Language { get; set; } = "";

        public void WriteCode()
        {
            Console.WriteLine(Name + " is writing code in " + Language + ".");
        }
    }
}