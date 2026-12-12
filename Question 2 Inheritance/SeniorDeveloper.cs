namespace Q2_Inheritance
{
    // SeniorDeveloper inherits from Developer (multilevel inheritance:
    // Employee -> Developer -> SeniorDeveloper)
    public class SeniorDeveloper : Developer
    {
        public int YearsOfExperience { get; set; }
    }
}