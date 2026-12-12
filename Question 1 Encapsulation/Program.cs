using Q1_Encapsulation;

Student student = new Student();
student.Name = "Ajit";
student.Marks = 85;   // valid mark

Console.WriteLine("Name  : " + student.Name);
Console.WriteLine("Marks : " + student.Marks);
Console.WriteLine("Grade : " + student.GetGrade());

Console.WriteLine();
Console.WriteLine("Trying to set an invalid mark (150)...");
student.Marks = 150;  // invalid mark - will be ignored

Console.WriteLine("Marks : " + student.Marks);
Console.WriteLine("Grade : " + student.GetGrade());