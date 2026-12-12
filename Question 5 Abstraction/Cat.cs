namespace Q5_Abstraction
{
    public class Cat : Pet
    {
        public override void MakeSound()
        {
            Console.WriteLine(Name + " says: Meow!");
        }
    }
}