using Q2_Inheritance;

Manager manager = new Manager();
manager.Name = "Sita Sharma";
manager.Salary = 120000;
manager.TeamSize = 8;

Console.WriteLine("----- Manager -----");
manager.ShowDetails();     // inherited from Employee
Console.WriteLine("Team Size : " + manager.TeamSize);
manager.HoldMeeting();     // Manager's own method

Console.WriteLine();

SeniorDeveloper seniorDev = new SeniorDeveloper();
seniorDev.Name = "Ram Karki";
seniorDev.Salary = 95000;
seniorDev.Language = "C#";
seniorDev.YearsOfExperience = 6;

Console.WriteLine("----- Senior Developer -----");
seniorDev.ShowDetails();   // inherited from Employee
Console.WriteLine("Language   : " + seniorDev.Language);
Console.WriteLine("Experience : " + seniorDev.YearsOfExperience + " years");
seniorDev.WriteCode();     // inherited from Developer