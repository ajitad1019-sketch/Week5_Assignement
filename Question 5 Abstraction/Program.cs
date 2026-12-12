using Q5_Abstraction;

Dog dog = new Dog();
dog.Name = "Tommy";

Cat cat = new Cat();
cat.Name = "Kitty";

Console.WriteLine("----- Dog -----");
dog.Eat();
dog.MakeSound();
dog.Fetch();

Console.WriteLine();
Console.WriteLine("----- Cat -----");
cat.Eat();
cat.MakeSound();

Console.WriteLine();
Console.WriteLine("Trying to set an empty name for the cat...");
cat.Name = "";
Console.WriteLine("Cat's name is still: " + cat.Name);