namespace Q5_Abstraction
{
    public class Dog : Pet
    {
        public override void MakeSound()
        {
            Console.WriteLine(Name + " says: Woof Woof!");
        }

        // Extra method only in Dog
        public void Fetch()
        {
            Console.WriteLine(Name + " is fetching the ball");
        }
    }
}