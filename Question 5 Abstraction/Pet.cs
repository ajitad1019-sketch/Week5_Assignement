namespace Q5_Abstraction
{
    // Abstract class - cannot be created directly with "new Pet()"
    public abstract class Pet
    {
        private string name = "Unknown";

        public string Name
        {
            get { return name; }
            set
            {
                // Do not allow null, empty or whitespace-only names
                if (!string.IsNullOrWhiteSpace(value))
                {
                    name = value;
                }
                else
                {
                    Console.WriteLine("Name cannot be empty. Keeping the name as \"" + name + "\".");
                }
            }
        }

        // Abstract method - no body; every child class MUST override it
        public abstract void MakeSound();

        // Normal method - shared by all child classes
        public void Eat()
        {
            Console.WriteLine(name + " is eating");
        }
    }
}