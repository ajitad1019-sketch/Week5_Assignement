namespace Q1_Encapsulation
{
    public class Student
    {
        // Private field - cannot be accessed directly from outside the class
        private int marks;

        // Auto-implemented property
        public string Name { get; set; } = "";

        // Public property that protects the private field
        public int Marks
        {
            get { return marks; }
            set
            {
                // Only accept values from 0 to 100; ignore anything else
                if (value >= 0 && value <= 100)
                {
                    marks = value;
                }
            }
        }

        public string GetGrade()
        {
            if (marks >= 80)
                return "A";
            else if (marks >= 60)
                return "B";
            else if (marks >= 40)
                return "C";
            else
                return "Fail";
        }
    }
}